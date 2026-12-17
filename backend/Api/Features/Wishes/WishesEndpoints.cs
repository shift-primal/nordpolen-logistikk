using Api.Features.Children;

namespace Api.Features.Wishes;

public static class WishesEndpoints
{
	public static void MapWishesEndpoints(this IEndpointRouteBuilder app)
	{
		var wishes = app.MapGroup("/api/wishes");
		var childWishes = app.MapGroup("/api/children/{childId:guid}/wishes");

		wishes.MapGet(
			"/",
			async (WishRepository repo) =>
			{
				var res = await repo.GetAll();
				return Results.Ok(res.Select(WishResponse.FromWish));
			}
		);

		wishes.MapGet(
			"/{id:guid}",
			async (Guid id, WishRepository repo) =>
			{
				var wish = await repo.GetById(id);
				return wish is null ? Results.NotFound() : Results.Ok(WishResponse.FromWish(wish));
			}
		);

		wishes.MapPost(
			"/{id:guid}/approve",
			async (Guid id, WishRepository wishRepo, ChildRepository childRepo) =>
			{
				var wish = await wishRepo.GetById(id);
				if (wish is null)
					return Results.NotFound();

				if (wish.Status == WishStatus.Approved)
					return Results.Problem("Ønsket er allerede godkjent.", statusCode: 409);

				var child = await childRepo.GetById(wish.ChildId);
				if (!wish.CanApprove(child!.Score))
					return Results.Problem(
						"Barn med negativ poengsum kan ikke få ønsker godkjent.",
						statusCode: 409
					);

				await wishRepo.SetStatus(id, WishStatus.Approved);
				return Results.Ok(
					WishResponse.FromWish(wish with { Status = WishStatus.Approved })
				);
			}
		);

		wishes.MapPost(
			"/{id:guid}/reject",
			async (Guid id, WishRepository wishRepo) =>
			{
				var wish = await wishRepo.GetById(id);
				if (wish is null)
					return Results.NotFound();

				if (!wish.CanReject())
					return Results.Problem(
						"Ønsket kan ikke avvises, da det allerede er godkjent eller avvist.",
						statusCode: 409
					);

				await wishRepo.SetStatus(id, WishStatus.Rejected);
				return Results.Ok(
					WishResponse.FromWish(wish with { Status = WishStatus.Rejected })
				);
			}
		);

		childWishes.MapGet(
			"/",
			async (Guid childId, WishRepository wishRepo, ChildRepository childRepo) =>
			{
				if (await childRepo.GetById(childId) is null)
					return Results.NotFound();

				var result = await wishRepo.GetByChild(childId);
				return Results.Ok(result.Select(WishResponse.FromWish));
			}
		);

		childWishes.MapPost(
			"/",
			async (
				Guid childId,
				WishRequest req,
				WishRepository wishRepo,
				ChildRepository childRepo
			) =>
			{
				if (await childRepo.GetById(childId) is null)
					return Results.NotFound();

				var wish = await wishRepo.Create(childId, req);
				return Results.Created($"/api/wishes/{wish.Id}", WishResponse.FromWish(wish));
			}
		);
	}
}
