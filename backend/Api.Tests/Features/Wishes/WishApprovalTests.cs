using Api.Features.Wishes;

namespace Api.Tests.Features.Wishes;

public class WishApprovalTests
{
	private static Wish WishWith(WishStatus status) =>
		new()
		{
			Id = Guid.NewGuid(),
			ChildId = Guid.NewGuid(),
			Title = "Sykkel",
			Priority = 1,
			Status = status,
			CreatedAt = DateTime.UtcNow,
		};

	[Theory]
	[InlineData(1)]
	[InlineData(0)]
	public void CanApprove_PendingWish_NonNegativeScore_IsAllowed(int score)
	{
		Assert.True(WishWith(WishStatus.Pending).CanApprove(score));
	}

	[Theory]
	[InlineData(-1)]
	[InlineData(-100)]
	public void CanApprove_PendingWish_NegativeScore_IsRefused(int score)
	{
		Assert.False(WishWith(WishStatus.Pending).CanApprove(score));
	}

	[Theory]
	[InlineData(1)]
	[InlineData(-1)]
	public void CanApprove_AlreadyApprovedWish_IsRefused(int score)
	{
		Assert.False(WishWith(WishStatus.Approved).CanApprove(score));
	}

	[Fact]
	public void CanReject_ApprovedWish_IsRefused_SoItStaysApproved()
	{
		Assert.False(WishWith(WishStatus.Approved).CanReject());
	}

	[Fact]
	public void CanReject_PendingWish_IsAllowed()
	{
		Assert.True(WishWith(WishStatus.Pending).CanReject());
	}
}
