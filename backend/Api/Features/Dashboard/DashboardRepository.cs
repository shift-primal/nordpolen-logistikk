using Dapper;
using Npgsql;

namespace Api.Features.Dashboard;

public class DashboardRepository(NpgsqlDataSource db)
{
	public async Task<int> CountEvents()
	{
		await using var conn = await db.OpenConnectionAsync();

		return await conn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM event");
	}

	public async Task<int> CountApprovedWishes()
	{
		await using var conn = await db.OpenConnectionAsync();

		return await conn.ExecuteScalarAsync<int>(
			"SELECT COUNT(*) FROM wish WHERE status = 'approved'"
		);
	}

	public async Task<IEnumerable<RecentEvent>> GetRecentEvents(int limit)
	{
		await using var conn = await db.OpenConnectionAsync();

		return await conn.QueryAsync<RecentEvent>(
			"""
			SELECT
			e.id,
			e.child_id,
			c.name AS child_name,
			e.description,
			e.date,
			e.points
			FROM event e
			JOIN child c ON c.id = e.child_id
			ORDER BY e.date DESC, e.created_at DESC
			LIMIT @Limit
			""",
			new { Limit = limit }
		);
	}
}
