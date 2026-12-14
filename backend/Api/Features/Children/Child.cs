namespace Api.Features.Children;

public record Child
{
	public required Guid Id { get; init; }
	public required string Name { get; init; }
	public required DateOnly BirthDate { get; init; }
	public required string Country { get; init; }
	public required DateTime CreatedAt { get; init; }

	public int AgeOn(DateOnly today)
	{
		var age = today.Year - BirthDate.Year;

		if (BirthDate.AddYears(age) > today)
		{
			age--;
		}

		return age;
	}
}
