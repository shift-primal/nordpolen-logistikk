using Api.Features.Children;

namespace Api.Features.Events;

public static class EventsEndpoints
{
	public static void MapEventsEndpoints(this IEndpointRouteBuilder app)
	{
		var events = app.MapGroup("/api/events");
		var childEvents = app.MapGroup("/api/children/{childId:guid}/events");

		events.MapGet(
			"/",
			async (EventRepository repo) =>
			{
				var res = await repo.GetAll();
				return Results.Ok(res.Select(EventResponse.FromEvent));
			}
		);

		events.MapGet(
			"/{id:guid}",
			async (Guid id, EventRepository repo) =>
			{
				var ev = await repo.GetById(id);
				return ev is null ? Results.NotFound() : Results.Ok(EventResponse.FromEvent(ev));
			}
		);

		events.MapPut(
			"/{id:guid}",
			async (Guid id, EventRequest req, EventRepository repo) =>
				await repo.Update(id, req) ? Results.NoContent() : Results.NotFound()
		);

		events.MapDelete(
			"/{id:guid}",
			async (Guid id, EventRepository repo) =>
				await repo.Delete(id) ? Results.NoContent() : Results.NotFound()
		);

		childEvents.MapGet(
			"/",
			async (Guid childId, EventRepository eventRepo, ChildRepository childRepo) =>
			{
				if (await childRepo.GetById(childId) is null)
					return Results.NotFound();

				var result = await eventRepo.GetByChild(childId);
				return Results.Ok(result.Select(EventResponse.FromEvent));
			}
		);

		childEvents.MapPost(
			"/",
			async (
				Guid childId,
				EventRequest req,
				EventRepository eventRepo,
				ChildRepository childRepo
			) =>
			{
				if (await childRepo.GetById(childId) is null)
					return Results.NotFound();

				var ev = await eventRepo.Create(childId, req);
				return Results.Created($"/api/events/{ev.Id}", EventResponse.FromEvent(ev));
			}
		);
	}
}
