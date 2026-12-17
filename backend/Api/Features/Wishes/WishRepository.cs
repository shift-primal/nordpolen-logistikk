using Dapper;
using Npgsql;

namespace Api.Features.Wishes;

public class WishRepository(NpgsqlDataSource db)
{
	private const string Columns = "id, child_id, title, description, priority, status, created_at";

	public async Task<IEnumerable<Wish>> GetAll()
	{
		await using var conn = await db.OpenConnectionAsync();
		return await conn.QueryAsync<Wish>($"SELECT {Columns} FROM wish ORDER BY created_at DESC");
	}

	public async Task<IEnumerable<Wish>> GetByChild(Guid childId)
	{
		await using var conn = await db.OpenConnectionAsync();
		return await conn.QueryAsync<Wish>(
			$"SELECT {Columns} FROM wish WHERE child_id = @ChildId ORDER BY created_at DESC",
			new { ChildId = childId }
		);
	}

	public async Task<Wish?> GetById(Guid id)
	{
		await using var conn = await db.OpenConnectionAsync();
		return await conn.QuerySingleOrDefaultAsync<Wish>(
			$"SELECT {Columns} FROM wish WHERE id = @Id",
			new { Id = id }
		);
	}

	public async Task<Wish> Create(Guid childId, WishRequest req)
	{
		await using var conn = await db.OpenConnectionAsync();
		return await conn.QuerySingleAsync<Wish>(
			$"""
			INSERT INTO wish (child_id, title, description, priority)
			VALUES (@ChildId, @Title, @Description, @Priority)
			RETURNING {Columns}
			""",
			new
			{
				ChildId = childId,
				req.Title,
				req.Description,
				req.Priority,
			}
		);
	}

	public async Task<bool> SetStatus(Guid id, WishStatus status)
	{
		await using var conn = await db.OpenConnectionAsync();
		var rows = await conn.ExecuteAsync(
			"UPDATE wish SET status = @Status WHERE id = @Id",
			new { Id = id, Status = status.ToString().ToLowerInvariant() }
		);
		return rows > 0;
	}
}
