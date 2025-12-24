using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Application.DTOs
{
    public class ContactMessageDto
    {

        [Display(Name = "Full Name")]
        [/*RegularExpression(@"^[a-zA-Z]+$"*/RegularExpression(@"^[A-Za-z]+(?: [A-Za-z]+)*$", ErrorMessage = "Full name can only contain letters.")]
        [Required(ErrorMessage = "Full name is required")]

        public string FullName { get; set; } = null!;
        [Required]
        [EmailAddress(ErrorMessage = "Please Enter a valid email address")]
        public string Email { get; set; } = null!;

        [Required]
        public string Message { get; set; } = null!;
    }
}
