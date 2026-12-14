using Dapper;
using Npgsql;

namespace Api.Features.Children;

public static class ChildrenEndpoints
{
	public static void MapChildrenEndpoints(this IEndpointRouteBuilder app)
	{
		app.MapGet(
			"/api/children",
			async (NpgsqlDataSource db) =>
			{
				await using var conn = await db.OpenConnectionAsync();

				var children = await conn.QueryAsync<Child>(
					"""
							SELECT id, name, birth_date, country, created_at
							FROM child
							ORDER BY name
							"""
				);

				var today = DateOnly.FromDateTime(DateTime.Today);

				var result = children.Select(child => new ChildListItem(
					child.Id,
					child.Name,
					child.AgeOn(today),
					child.Country
				));

				return Results.Ok(result);
			}
		);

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
