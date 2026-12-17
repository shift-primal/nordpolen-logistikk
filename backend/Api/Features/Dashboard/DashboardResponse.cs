using Api.Features.Children;

namespace Api.Features.Dashboard;

public record DashboardTotals
{
	public required int Children { get; init; }
	public required int Events { get; init; }
	public required int ApprovedWishes { get; init; }
}

public record StatusCounts
{
	public required int Nice { get; init; }
	public required int UnderReview { get; init; }
	public required int Naughty { get; init; }

	public static StatusCounts From(IEnumerable<Child> children)
	{
		var statuses = children.Select(c => Scoring.StatusFor(c.Score)).ToList();

		return new()
		{
			Nice = statuses.Count(s => s == BehaviourStatus.Nice),
			UnderReview = statuses.Count(s => s == BehaviourStatus.UnderReview),
			Naughty = statuses.Count(s => s == BehaviourStatus.Naughty),
		};
	}
}

public record CountryStats
{
	public required string Country { get; init; }
	public required int Children { get; init; }
	public required StatusCounts ByStatus { get; init; }
}

public record RecentEvent
{
	public required Guid Id { get; init; }
	public required Guid ChildId { get; init; }
	public required string ChildName { get; init; }
	public required string Description { get; init; }
	public required DateOnly Date { get; init; }
	public required int Points { get; init; }
}

public record TopChild
{
	public required Guid Id { get; init; }
	public required string Name { get; init; }
	public required int Score { get; init; }

	public static TopChild FromChild(Child child) =>
		new()
		{
			Id = child.Id,
			Name = child.Name,
			Score = child.Score,
		};
}

public record TopChildren
{
	public required List<TopChild> Nice { get; init; }
	public required List<TopChild> Naughty { get; init; }
}

public record DashboardResponse
{
	public required DashboardTotals Totals { get; init; }
	public required StatusCounts ByStatus { get; init; }
	public required List<CountryStats> ByCountry { get; init; }
	public required List<RecentEvent> RecentEvents { get; init; }
	public required TopChildren TopChildren { get; init; }

	private const int TopChildrenCount = 3;

	public static DashboardResponse From(
		List<Child> children,
		int eventCount,
		int approvedWishes,
		IEnumerable<RecentEvent> recentEvents
	) =>
		new()
		{
			Totals = new()
			{
				Children = children.Count,
				Events = eventCount,
				ApprovedWishes = approvedWishes,
			},
			ByStatus = StatusCounts.From(children),
			ByCountry = children
				.GroupBy(c => c.Country)
				.Select(g => new CountryStats
				{
					Country = g.Key,
					Children = g.Count(),
					ByStatus = StatusCounts.From(g),
				})
				.OrderByDescending(c => c.Children)
				.ThenBy(c => c.Country)
				.ToList(),
			RecentEvents = recentEvents.ToList(),
			TopChildren = new()
			{
				Nice = children
					.Where(c => Scoring.StatusFor(c.Score) == BehaviourStatus.Nice)
					.OrderByDescending(c => c.Score)
					.Take(TopChildrenCount)
					.Select(TopChild.FromChild)
					.ToList(),
				Naughty = children
					.Where(c => Scoring.StatusFor(c.Score) == BehaviourStatus.Naughty)
					.OrderBy(c => c.Score)
					.Take(TopChildrenCount)
					.Select(TopChild.FromChild)
					.ToList(),
			},
		};
}
