using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Application.DTOs.Auth
{
    // Application/DTOs/Account/UpdateProfileDto.cs
    public class UpdateProfileDto
    {
        [Display(Name = "Full Name")]
        [RegularExpression(@"^[A-Za-z]+(?: [A-Za-z]+)*$", ErrorMessage = "Full name can only contain letters.")]
        public string FullName { get; set; } = string.Empty;
        [Display(Name = "Phone Number")]
        [RegularExpression(
    @"^\+?[0-9]{10,15}$",
    ErrorMessage = "Phone number must contain 10 to 15 digits and may start with +."
)]
        public string PhoneNumber { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        [Display(Name = "Profile Image")]
        //[FileExtensions(Extensions = "jpg,jpeg,png", ErrorMessage = "Only JPG and PNG images are allowed.")]
        public IFormFile? ProfileImage { get; set; }

        public string ExistingImageUrl { get; set; } = string.Empty;
    }

}
