
using System.ComponentModel.DataAnnotations;

namespace Sunridge_Family_Practice.ViewModels;

public class ContactViewModel
{
    public static readonly string[] Reasons =
    [
        "General question",
        "Request a callback to book",
        "Accounts and medical aid",
        "Other"
    ];

    [Required, StringLength(100, MinimumLength = 2),
     Display(Name = "Your name")]
    public string Name { get; set; } = "";

    [Required, EmailAddress, StringLength(254)]
    public string Email { get; set; } = "";

    [Required, Phone, StringLength(20),
     Display(Name = "Phone number")]
    public string Phone { get; set; } = "";

    [Required, Display(Name = "Reason for contacting us")]
    public string Reason { get; set; } = "";

    [Required, StringLength(600, MinimumLength = 10)]
    public string Message { get; set; } = "";

    // Honeypot: hidden from legitimate visitors.
    public string? Website { get; set; }

    // Timestamp used for basic bot protection.
    public string? Stamp { get; set; }
}
