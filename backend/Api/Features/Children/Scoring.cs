namespace Api.Features.Children;

public enum BehaviourStatus
{
	Nice,
	UnderReview,
	Naughty,
}

public static class Scoring
{
	public static BehaviourStatus StatusFor(int score) =>
		score switch
		{
			> 0 => BehaviourStatus.Nice,
			0 => BehaviourStatus.UnderReview,
			_ => BehaviourStatus.Naughty,
		};
}
