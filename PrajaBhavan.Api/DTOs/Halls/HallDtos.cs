namespace PrajaBhavan.Api.DTOs.Halls;

public sealed class FunctionHallDto
{
    public int FunctionHallId { get; init; }
    public string Name { get; init; } = string.Empty;
    public int? Capacity { get; init; }
    public bool IsActive { get; init; }
}