namespace Api.Features.Children;

public static class ChildrenEndpoints
{
	public static void MapChildrenEndpoints(this IEndpointRouteBuilder app)
	{
		var group = app.MapGroup("/api/children");

		group.MapGet(
			"/",
			async (ChildRepository repo) =>
			{
				var children = await repo.GetAll();
				return Results.Ok(children.Select(ChildResponse.FromChild));
			}
		);

		group.MapGet(
			"/{id:guid}",
			async (Guid id, ChildRepository repo) =>
			{
				var child = await repo.GetById(id);
				return child is null
					? Results.NotFound()
					: Results.Ok(ChildResponse.FromChild(child));
			}
		);

		group.MapPost(
			"/",
			async (ChildRequest req, ChildRepository repo) =>
			{
				var child = await repo.Create(req);
				return Results.Created($"/api/children/{child.Id}", ChildResponse.FromChild(child));
			}
		);

		group.MapPut(
			"/{id:guid}",
			async (Guid id, ChildRequest req, ChildRepository repo) =>
				await repo.Update(id, req) ? Results.NoContent() : Results.NotFound()
		);

		group.MapDelete(
			"/{id:guid}",
			async (Guid id, ChildRepository repo) =>
				await repo.Delete(id) ? Results.NoContent() : Results.NotFound()
		);
	}
}
