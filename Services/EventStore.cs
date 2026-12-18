using System.ComponentModel.DataAnnotations;
using EventEase.Models;

namespace EventEase.Services;

public sealed class EventStore
{
    private readonly List<ManagedEvent> _events = new();
    private readonly Dictionary<Guid, List<AttendanceEntry>> _attendanceByEvent = new();

    public IReadOnlyList<ManagedEvent> Events => _events;

    public ManagedEvent Add(string name, DateOnly startDate, DateOnly endDate, string location, string description)
    {
        var savedEvent = new ManagedEvent(Guid.NewGuid(), name, startDate, endDate, location, description);
        _events.Add(savedEvent);
        return savedEvent;
    }

    public ManagedEvent? Find(Guid id) => _events.Find(savedEvent => savedEvent.Id == id);

    public IReadOnlyList<AttendanceEntry> GetAttendance(Guid eventId) =>
        _attendanceByEvent.TryGetValue(eventId, out var attendees)
            ? attendees
            : Array.Empty<AttendanceEntry>();

    public bool TryAddAttendee(Guid eventId, AttendeeDetails details, out string? error)
    {
        error = null;
        if (Find(eventId) is null)
        {
            error = "This event is no longer available.";
            return false;
        }

        var attendee = new AttendeeDetails
        {
            FirstName = details.FirstName?.Trim() ?? string.Empty,
            LastName = details.LastName?.Trim() ?? string.Empty,
            Email = details.Email?.Trim() ?? string.Empty
        };
        var validationResults = new List<ValidationResult>();
        if (!Validator.TryValidateObject(attendee, new ValidationContext(attendee), validationResults, validateAllProperties: true))
        {
            error = string.Join(" ", validationResults.Select(result => result.ErrorMessage));
            return false;
        }

        var attendees = GetOrCreateAttendance(eventId);
        if (attendees.Exists(existing => string.Equals(existing.Email, attendee.Email, StringComparison.OrdinalIgnoreCase)))
        {
            error = "An attendee with this email address is already on the list.";
            return false;
        }

        attendees.Add(new AttendanceEntry(
            Guid.NewGuid(),
            attendee.FirstName,
            attendee.LastName,
            attendee.Email,
            CheckedInAt: null));
        return true;
    }

    public bool TrySetCheckedIn(Guid eventId, Guid attendeeId, bool isCheckedIn, out string? error)
    {
        error = null;
        if (!_attendanceByEvent.TryGetValue(eventId, out var attendees))
        {
            error = "This attendee could not be found.";
            return false;
        }

        var attendeeIndex = attendees.FindIndex(attendee => attendee.Id == attendeeId);
        if (attendeeIndex < 0)
        {
            error = "This attendee could not be found.";
            return false;
        }

        var attendee = attendees[attendeeIndex];
        attendees[attendeeIndex] = attendee with
        {
            CheckedInAt = isCheckedIn ? attendee.CheckedInAt ?? DateTimeOffset.UtcNow : null
        };
        return true;
    }

    private List<AttendanceEntry> GetOrCreateAttendance(Guid eventId)
    {
        if (!_attendanceByEvent.TryGetValue(eventId, out var attendees))
        {
            attendees = new List<AttendanceEntry>();
            _attendanceByEvent.Add(eventId, attendees);
        }

        return attendees;
    }
}
