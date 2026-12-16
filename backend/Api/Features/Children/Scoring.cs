namespace Api.Features.Children;

public enum BehaviourStatus
{
	Nice,
	Neutral,
	Naughty,
}

public static class Scoring
{
	public static BehaviourStatus StatusFor(int score) =>
		score switch
		{
			> 0 => BehaviourStatus.Nice,
			0 => BehaviourStatus.Neutral,
			_ => BehaviourStatus.Naughty,
		};
}
