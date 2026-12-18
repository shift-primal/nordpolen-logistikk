using Api.Features.Children;

namespace Api.Tests.Features.Children;

public class ScoringTests
{
	[Theory]
	[InlineData(1)]
	[InlineData(42)]
	[InlineData(int.MaxValue)]
	public void StatusFor_PositiveScore_IsNice(int score)
	{
		Assert.Equal(BehaviourStatus.Nice, Scoring.StatusFor(score));
	}

	[Fact]
	public void StatusFor_ZeroScore_IsUnderReview()
	{
		Assert.Equal(BehaviourStatus.UnderReview, Scoring.StatusFor(0));
	}

	[Theory]
	[InlineData(-1)]
	[InlineData(-42)]
	[InlineData(int.MinValue)]
	public void StatusFor_NegativeScore_IsNaughty(int score)
	{
		Assert.Equal(BehaviourStatus.Naughty, Scoring.StatusFor(score));
	}
}
