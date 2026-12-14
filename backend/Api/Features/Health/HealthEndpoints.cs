using Dapper;
using Npgsql;

namespace Api.Features.Health;

public static class HealthEndpoints
{
	public static void MapHealthEndpoints(this IEndpointRouteBuilder app)
	{
		app.MapGet(
			"/api/health/db",
			async (NpgsqlDataSource db) =>
			{
				await using var conn = await db.OpenConnectionAsync();

				var result = await conn.ExecuteScalarAsync<int>("SELECT 1");

				return result == 1 ? Results.Ok() : Results.Problem("Database health check failed");
			}
		);
	}
}
