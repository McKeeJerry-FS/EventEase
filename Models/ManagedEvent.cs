namespace EventEase.Models;

public sealed record ManagedEvent(
    Guid Id,
    string Name,
    DateOnly StartDate,
    DateOnly EndDate,
    string Location,
    string Description);
