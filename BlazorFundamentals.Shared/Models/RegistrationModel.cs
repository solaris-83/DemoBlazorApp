using System.ComponentModel.DataAnnotations;

namespace BlazorFundamentals.Models;

public enum Track { Web, Mobile, Data }

/// <summary>Form model. DataAnnotations attributes drive the validation rules.</summary>
public class RegistrationModel
{
    [Required(ErrorMessage = "Enter your name.")]
    [StringLength(40, MinimumLength = 2, ErrorMessage = "Name must be 2 to 40 characters.")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Enter your email.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; } = "";

    [Range(13, 120, ErrorMessage = "Age must be between 13 and 120.")]
    public int Age { get; set; } = 18;

    public Track Track { get; set; } = Track.Web;

    public DateTime StartDate { get; set; } = DateTime.Today.AddDays(7);

    [Range(typeof(bool), "true", "true", ErrorMessage = "Accept the terms to continue.")]
    public bool AcceptTerms { get; set; }
}
