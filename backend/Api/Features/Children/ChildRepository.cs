using Dapper;
using Npgsql;

namespace Api.Features.Children;

public class ChildRepository(NpgsqlDataSource db)
{
	private const string Columns = "id, name, birth_date, country, created_at";

	private const string SelectWithScore = $"""
		SELECT {Columns},
		(SELECT COALESCE(SUM(e.points), 0)::int FROM event e WHERE e.child_id = c.id) AS score
		FROM child c
		""";

	public async Task<IEnumerable<Child>> GetAll()
	{
		await using var conn = await db.OpenConnectionAsync();
		return await conn.QueryAsync<Child>($"{SelectWithScore} ORDER BY c.name");
	}

	public async Task<Child?> GetById(Guid id)
	{
		await using var conn = await db.OpenConnectionAsync();
		return await conn.QuerySingleOrDefaultAsync<Child>(
			$"{SelectWithScore} WHERE c.id = @Id",
			new { Id = id }
		);
	}

	public async Task<Child> Create(ChildRequest req)
	{
		await using var conn = await db.OpenConnectionAsync();
		return await conn.QuerySingleAsync<Child>(
			$"""
			INSERT INTO child (name, birth_date, country)
			VALUES (@Name, @BirthDate, @Country)
			RETURNING {Columns}, 0 AS score
			""",
			req
		);
	}

	public async Task<bool> Update(Guid id, ChildRequest req)
	{
		await using var conn = await db.OpenConnectionAsync();
		var rows = await conn.ExecuteAsync(
			"""
			UPDATE child
			SET name = @Name, birth_date = @BirthDate, country = @Country
			WHERE id = @Id
			""",
			new
			{
				Id = id,
				req.Name,
				req.BirthDate,
				req.Country,
			}
		);
		return rows > 0;
	}

	public async Task<bool> Delete(Guid id)
	{
		await using var conn = await db.OpenConnectionAsync();
		var rows = await conn.ExecuteAsync("DELETE FROM child WHERE id = @Id", new { Id = id });
		return rows > 0;
	}
}
