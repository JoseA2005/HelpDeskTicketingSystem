using System.ComponentModel.DataAnnotations;

namespace HelpDesk.Web.Models.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please select your role.")]
    [Display(Name = "Log in as")]
    public string Role { get; set; } = "Employee";

    public bool RememberMe { get; set; }
}