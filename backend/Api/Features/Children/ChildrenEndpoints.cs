using Dapper;
using Npgsql;

namespace Api.Features.Children;

public static class ChildrenEndpoints
{
	public static void MapChildrenEndpoints(this IEndpointRouteBuilder app)
	{
		app.MapGet(
			"/api/children/{id}",
			async (Guid id, NpgsqlDataSource db) =>
			{
				await using var conn = await db.OpenConnectionAsync();

				var child = await conn.QuerySingleOrDefaultAsync<Child>(
					"""
                    SELECT id, name, birth_date, country, created_at
                    FROM child
                    WHERE id = @Id
                    """,
					new { Id = id }
				);

				return child is null ? Results.NotFound() : Results.Ok(child);
			}
		);
	}
}
