using System.ComponentModel.DataAnnotations;

namespace Api.Features.Events;

public record Event
{
	public required Guid Id { get; init; }
	public required Guid ChildId { get; init; }
	public required string Description { get; init; }
	public required DateOnly Date { get; init; }
	public required int Points { get; init; }
	public required DateTime CreatedAt { get; init; }
}

public record EventRequest
{
	[Required, MaxLength(500)]
	public required string Description { get; init; }
	public required DateOnly Date { get; init; }

	[Range(-10, 10)]
	public required int Points { get; init; }
}

public record EventResponse
{
	public required Guid Id { get; init; }
	public required Guid ChildId { get; init; }
	public required string Description { get; init; }
	public required DateOnly Date { get; init; }
	public required int Points { get; init; }

	public static EventResponse FromEvent(Event ev) =>
		new()
		{
			Id = ev.Id,
			ChildId = ev.ChildId,
			Description = ev.Description,
			Date = ev.Date,
			Points = ev.Points,
		};
}
