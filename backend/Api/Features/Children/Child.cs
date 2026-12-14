namespace Api.Features.Children;

public record Child
{
	public required Guid Id { get; init; }
	public required string Name { get; init; }
	public required DateTime BirthDate { get; init; }
	public required string Country { get; init; }
	public required DateTime CreatedAt { get; init; }
};
