using Dapper;
using Npgsql;

namespace Api.Features.Children;

public class ChildRepository(NpgsqlDataSource db)
{
	private const string Columns = "id, name, birth_date, country, created_at";

	public async Task<IEnumerable<Child>> GetAll()
	{
		await using var conn = await db.OpenConnectionAsync();
		return await conn.QueryAsync<Child>($"SELECT {Columns} FROM child ORDER BY name");
	}

	public async Task<Child?> GetById(Guid id)
	{
		await using var conn = await db.OpenConnectionAsync();
		return await conn.QuerySingleOrDefaultAsync<Child>(
			$"SELECT {Columns} FROM child WHERE id = @Id",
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
			RETURNING {Columns}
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
