using Api.Features.Children;

namespace Api.Features.Dashboard;

public static class DashboardEndpoints
{
	private const int RecentEventLimit = 5;

	public static void MapDashboardEndpoints(this IEndpointRouteBuilder app)
	{
		app.MapGet(
			"/api/dashboard",
			async (ChildRepository children, DashboardRepository dashboard) =>
			{
				var allChildren = (await children.GetAll()).ToList();
				var eventCount = await dashboard.CountEvents();
				var approvedWishes = await dashboard.CountApprovedWishes();
				var recentEvents = await dashboard.GetRecentEvents(RecentEventLimit);

				return Results.Ok(
					DashboardResponse.From(allChildren, eventCount, approvedWishes, recentEvents)
				);
			}
		);
	}
}
