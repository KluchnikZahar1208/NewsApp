using System;
using System.ComponentModel.DataAnnotations;

namespace NewsApp.Application.DTOs
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "Inter email")]
        [EmailAddress(ErrorMessage = "Incorrect email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Inter password")]
        [MinLength(5, ErrorMessage = "The password must contain at least 5 characters.")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Inter confirm password")]
        [Compare(nameof(Password), ErrorMessage = "The passwords don't match")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}