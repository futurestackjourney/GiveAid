using GiveAid.Domain.Models;
using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Application.DTOs
{
    //public class DonationCreateDto
    //{
    //    public int CauseId { get; set; }
    //    public string CauseName { get; set; } = string.Empty;

    //    //Donation amount
    //    [Required(ErrorMessage = "Donation amount is required.")]
    //    [Range(1, 1000000, ErrorMessage = "Amount must be greater than 0.")]
    //    public decimal Amount { get; set; }
    //    // NEW — donation amount list
    //    public List<decimal> AvailableAmounts { get; set; } = new List<decimal>
    //{
    //    5, 10, 20, 25, 50, 75, 100, 250, 500
    //};

    //    ////Card Detail
    //    [Required(ErrorMessage = "Card number is required.")]
    //    [StringLength(16, MinimumLength = 16, ErrorMessage = "Card number must be 16 digits.")]
    //    [RegularExpression(@"^(?:4[0-9]{12}(?:[0-9]{3})?|5[1-5][0-9]{14}|3[47][0-9]{13}|6(?:011|5[0-9]{2})[0-9]{12})$", ErrorMessage = "Card number is Invalid")]
    //    public string CardNumber { get; set; } = string.Empty;

    //    [Required(ErrorMessage = "CVC is required.")]
    //    [RegularExpression(@"^\d{3,4}$", ErrorMessage = "CVC must be 3 or 4 digits.")]
    //    public string CVV { get; set; } = string.Empty;


    //    [Required(ErrorMessage = "Expiry date is required.")]
    //    public DateTime ExpiryDate { get; set; }
    //    //[Required(ErrorMessage = "Expiry month is required.")]
    //    //[Range(1, 12, ErrorMessage = "Invalid month.")]
    //    //public int ExpiryMonth { get; set; }

    //    //[Required(ErrorMessage = "Expiry year is required.")]
    //    //[Range(25, 99, ErrorMessage = "Invalid year.")]
    //    //public int ExpiryYear { get; set; }

    //    [Display(Name = "Card Holder Name")]
    //    [Required(ErrorMessage = "Card holder name is required.")]
    //    [StringLength(50, ErrorMessage = "Card holder name cannot exceed 50 characters.")]
    //    [RegularExpression(@"^[A-Za-z]+(?: [A-Za-z]+)*$", ErrorMessage = "Card Holder Name can only contain letters.")]
    //    public string CardHolderName { get; set; } = string.Empty;


    //    //for drop down
    //    public List<DonationCause> AvailableCauses { get; set; } = new();

    //}

    public class DonationCreateDto
    {
        [Required]
        public int CauseId { get; set; }

        [Required]
        [Range(1, 1000000)]
        public decimal Amount { get; set; }

        // Payment details (nested)
        public CardPaymentDto Payment { get; set; } = new();

        // For dropdowns
        public List<DonationCause> AvailableCauses { get; set; } = new();
        public List<decimal> AvailableAmounts { get; set; } = new();
    }




    public class CardPaymentDto
    {
        [Required (ErrorMessage = "Card holder name is required")]
        [Display(Name = "Card Holder Name")]
        [StringLength(50, ErrorMessage = "Card holder name cannot exceed 50 characters.")]
        [RegularExpression(@"^[A-Za-z]+(?: [A-Za-z]+)*$", ErrorMessage = "Card Holder Name can only contain letters.")]
        public string CardHolderName { get; set; } = string.Empty;

        [Required (ErrorMessage ="Card Number is required")]
        [StringLength(16, MinimumLength = 16, ErrorMessage = "Card number must be 16 digits.")]
        [RegularExpression(@"^(?:4[0-9]{12}(?:[0-9]{3})?|5[1-5][0-9]{14}|3[47][0-9]{13}|6(?:011|5[0-9]{2})[0-9]{12})$", ErrorMessage = "Card number is Invalid")]
        public string CardNumber { get; set; } = string.Empty;

        [Required (ErrorMessage ="CVC is required")]
        [RegularExpression(@"^\d{3,4}$")]
        public string CVV { get; set; } = string.Empty;

        [Required (ErrorMessage ="Expiry Date is required")]
        [Display(Name = "Expiry Date")]
        public string ExpiryDate { get; set; } = string.Empty;
    }


}
