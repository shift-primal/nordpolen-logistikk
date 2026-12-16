using Api.Features.Children;

namespace Api.Features.Events;

public static class EventsEndpoints
{
	public static void MapEventsEndpoints(this IEndpointRouteBuilder app)
	{
		var group = app.MapGroup("/api/events");

		group.MapGet(
			"/",
			async (EventRepository repo) =>
			{
				var events = await repo.GetAll();
				return Results.Ok(events.Select(EventResponse.FromEvent));
			}
		);

		group.MapGet(
			"/{id:guid}",
			async (Guid id, EventRepository repo) =>
			{
				var ev = await repo.GetById(id);
				return ev is null ? Results.NotFound() : Results.Ok(EventResponse.FromEvent(ev));
			}
		);

		group.MapPut(
			"/{id:guid}",
			async (Guid id, EventRequest req, EventRepository repo) =>
				await repo.Update(id, req) ? Results.NoContent() : Results.NotFound()
		);

		group.MapDelete(
			"/{id:guid}",
			async (Guid id, EventRepository repo) =>
				await repo.Delete(id) ? Results.NoContent() : Results.NotFound()
		);

		var childEvents = app.MapGroup("/api/children/{childId:guid}/events");

		childEvents.MapGet(
			"/",
			async (Guid childId, EventRepository events, ChildRepository children) =>
			{
				if (await children.GetById(childId) is null)
					return Results.NotFound();

				var result = await events.GetByChild(childId);
				return Results.Ok(result.Select(EventResponse.FromEvent));
			}
		);

		childEvents.MapPost(
			"/",
			async (Guid childId, EventRequest req, EventRepository events, ChildRepository children) =>
			{
				if (await children.GetById(childId) is null)
					return Results.NotFound();

				var ev = await events.Create(childId, req);
				return Results.Created($"/api/events/{ev.Id}", EventResponse.FromEvent(ev));
			}
		);
	}
}
