namespace EventEase.Models;

public sealed record UserSession(
    Guid Id,
    RegistrationDetails User,
    DateTimeOffset StartedAt);
