using Api.Features.Children;

namespace Api.Tests.Features.Children;

public class AgeOnTests
{
	private static readonly DateOnly BirthDate = new(2015, 6, 15);

	[Fact]
	public void AgeOn_BirthdayAlreadyPassedThisYear_CountsThisYear()
	{
		var today = new DateOnly(2026, 12, 18);

		Assert.Equal(11, ChildResponse.AgeOn(BirthDate, today));
	}

	[Fact]
	public void AgeOn_BirthdayIsToday_CountsThisYear()
	{
		var today = new DateOnly(2026, 6, 15);

		Assert.Equal(11, ChildResponse.AgeOn(BirthDate, today));
	}

	[Fact]
	public void AgeOn_BirthdayNotYetThisYear_DoesNotCountThisYear()
	{
		var today = new DateOnly(2026, 6, 14);

		Assert.Equal(10, ChildResponse.AgeOn(BirthDate, today));
	}
}
