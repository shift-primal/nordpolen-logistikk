using Dapper;
using Npgsql;

namespace Api.Features.Events;

public class EventRepository(NpgsqlDataSource db)
{
	private const string Columns = "id, child_id, description, date, points, created_at";

	public async Task<IEnumerable<Event>> GetAll()
	{
		await using var conn = await db.OpenConnectionAsync();
		return await conn.QueryAsync<Event>(
			$"SELECT {Columns} FROM event ORDER BY date DESC, created_at DESC"
		);
	}

	public async Task<IEnumerable<Event>> GetByChild(Guid childId)
	{
		await using var conn = await db.OpenConnectionAsync();
		return await conn.QueryAsync<Event>(
			$"SELECT {Columns} FROM event WHERE child_id = @ChildId ORDER BY date DESC, created_at DESC",
			new { ChildId = childId }
		);
	}

	public async Task<Event?> GetById(Guid id)
	{
		await using var conn = await db.OpenConnectionAsync();
		return await conn.QuerySingleOrDefaultAsync<Event>(
			$"SELECT {Columns} FROM event WHERE id = @Id",
			new { Id = id }
		);
	}

	public async Task<Event> Create(Guid childId, EventRequest req)
	{
		await using var conn = await db.OpenConnectionAsync();
		return await conn.QuerySingleAsync<Event>(
			$"""
			INSERT INTO event (child_id, description, date, points)
			VALUES (@ChildId, @Description, @Date, @Points)
			RETURNING {Columns}
			""",
			new
			{
				ChildId = childId,
				req.Description,
				req.Date,
				req.Points,
			}
		);
	}

	public async Task<bool> Update(Guid id, EventRequest req)
	{
		await using var conn = await db.OpenConnectionAsync();
		var rows = await conn.ExecuteAsync(
			"""
			UPDATE event
			SET description = @Description, date = @Date, points = @Points
			WHERE id = @Id
			""",
			new
			{
				Id = id,
				req.Description,
				req.Date,
				req.Points,
			}
		);
		return rows > 0;
	}

	public async Task<bool> Delete(Guid id)
	{
		await using var conn = await db.OpenConnectionAsync();
		var rows = await conn.ExecuteAsync("DELETE FROM event WHERE id = @Id", new { Id = id });
		return rows > 0;
	}
}
