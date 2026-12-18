using System.ComponentModel.DataAnnotations;

namespace EventEase.Models;

public sealed class AttendeeDetails
{
    [Required(ErrorMessage = "Enter the attendee's first name.")]
    [StringLength(50, ErrorMessage = "First name must be 50 characters or fewer.")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter the attendee's last name.")]
    [StringLength(50, ErrorMessage = "Last name must be 50 characters or fewer.")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter the attendee's email address.")]
    [StringLength(254, ErrorMessage = "Email address must be 254 characters or fewer.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; } = string.Empty;
}
