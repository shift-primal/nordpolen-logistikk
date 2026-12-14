namespace Api.Features.Children;

public record Child
{
	public required Guid Id { get; init; }
	public required string Name { get; init; }
	public required DateOnly BirthDate { get; init; }
	public required string Country { get; init; }
	public required DateTime CreatedAt { get; init; }
}

public record ChildRequest
{
	public required string Name { get; init; }
	public required DateOnly BirthDate { get; init; }
	public required string Country { get; init; }
}

public record ChildResponse
{
	public required Guid Id { get; init; }
	public required string Name { get; init; }
	public required DateOnly BirthDate { get; init; }
	public required string Country { get; init; }

	public int Age
	{
		get
		{
			var today = DateOnly.FromDateTime(DateTime.Today);
			var age = today.Year - BirthDate.Year;
			if (BirthDate > today.AddYears(-age))
				age--;
			return age;
		}
	}

	public static ChildResponse FromChild(Child child) =>
		new()
		{
			Id = child.Id,
			Name = child.Name,
			BirthDate = child.BirthDate,
			Country = child.Country,
		};
}
