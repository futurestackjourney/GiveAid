using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Application.DTOs.Auth
{
    public class RegisterDto
    {
        [Display(Name = "Full Name")]
        [/*RegularExpression(@"^[a-zA-Z]+$"*/RegularExpression(@"^[A-Za-z]+(?: [A-Za-z]+)*$", ErrorMessage = "Full name can only contain letters.")]
        [Required(ErrorMessage = "Full name is required")]
        public string FullName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Email Address is required")]
        [EmailAddress(ErrorMessage = "Please Enter a valid email address")]
        public string Email { get; set; } = string.Empty;
        [Required(ErrorMessage = "Password is required")]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters long.")]
        [RegularExpression(@"^(?=.*\d)(?=.*\W).+$",ErrorMessage = "Password must contain at least one digit and one special character.")]
        public string Password { get; set; } = string.Empty;
        [Required(ErrorMessage = "Confirm Password is required")]
        [Display(Name ="Confirm Password")]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
