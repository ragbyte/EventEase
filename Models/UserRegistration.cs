using System.ComponentModel.DataAnnotations;

namespace EventEase.Models;

public class UserRegistration
{
    [Required(ErrorMessage = "Name is required")]
    [StringLength(50, ErrorMessage = "Name cannot exceed 50 characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Enter a valid email address")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Department is required")]
    public string Department { get; set; } = string.Empty;

    [Required(ErrorMessage = "Event is required")]
    public string EventName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required")]
    [RegularExpression(@"^\d{10}$",
        ErrorMessage = "Phone number must contain exactly 10 digits")]
    public string Phone { get; set; } = string.Empty;

    public bool Present { get; set; } = false;
}