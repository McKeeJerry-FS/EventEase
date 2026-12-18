namespace EventEase.Models;

public sealed record AttendanceEntry(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    DateTimeOffset? CheckedInAt)
{
    public bool IsCheckedIn => CheckedInAt.HasValue;
}
