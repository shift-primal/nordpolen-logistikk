using System.ComponentModel.DataAnnotations;

namespace Api.Features.Children;

public record Child
{
	public required Guid Id { get; init; }
	public required string Name { get; init; }
	public required DateOnly BirthDate { get; init; }
	public required string Country { get; init; }
	public required int Score { get; init; }
	public required DateTime CreatedAt { get; init; }
}

public record ChildRequest : IValidatableObject
{
	[Required]
	public required string Name { get; init; }
	public required DateOnly BirthDate { get; init; }

	[Required]
	public required string Country { get; init; }

	public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
	{
		if (BirthDate > DateOnly.FromDateTime(DateTime.Today))
		{
			yield return new ValidationResult(
				"Birth date cannot be in the future.",
				[nameof(BirthDate)]
			);
		}
	}
}

public record ChildResponse
{
	public required Guid Id { get; init; }
	public required string Name { get; init; }
	public required DateOnly BirthDate { get; init; }
	public int Age { get; init; }
	public required int Score { get; init; }
	public required BehaviourStatus Status { get; init; }
	public required string Country { get; init; }

	public static int AgeOn(DateOnly birthDate, DateOnly today)
	{
		var age = today.Year - birthDate.Year;
		if (birthDate > today.AddYears(-age))
		{
			age--;
		}
		return age;
	}

	public static ChildResponse FromChild(Child child) =>
		new()
		{
			Id = child.Id,
			Name = child.Name,
			BirthDate = child.BirthDate,
			Age = AgeOn(child.BirthDate, DateOnly.FromDateTime(DateTime.Today)),
			Score = child.Score,
			Status = Scoring.StatusFor(child.Score),
			Country = child.Country,
		};
}
