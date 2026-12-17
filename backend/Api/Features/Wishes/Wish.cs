using System.ComponentModel.DataAnnotations;

namespace Api.Features.Wishes;

public enum WishStatus
{
	Pending,
	Approved,
	Rejected,
}

public record Wish
{
	public required Guid Id { get; init; }
	public required Guid ChildId { get; init; }
	public required string Title { get; init; }
	public string? Description { get; init; }
	public required int Priority { get; init; }
	public required WishStatus Status { get; init; }
	public required DateTime CreatedAt { get; init; }

	public bool CanApprove(int childScore) => Status != WishStatus.Approved && childScore >= 0;

	public bool CanReject() => Status == WishStatus.Pending;
}

public record WishRequest
{
	[Required]
	public required string Title { get; init; }

	public string? Description { get; init; }

	[Range(1, 3)]
	public required int Priority { get; init; }
}

public record WishResponse
{
	public required Guid Id { get; init; }
	public required Guid ChildId { get; init; }
	public required string Title { get; init; }
	public string? Description { get; init; }
	public required int Priority { get; init; }
	public required WishStatus Status { get; init; }

	public static WishResponse FromWish(Wish wish) =>
		new()
		{
			Id = wish.Id,
			ChildId = wish.ChildId,
			Title = wish.Title,
			Description = wish.Description,
			Priority = wish.Priority,
			Status = wish.Status,
		};
}
