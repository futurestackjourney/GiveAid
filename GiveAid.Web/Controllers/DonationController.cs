using GiveAid.Application.DTOs;
using GiveAid.Application.Interfaces.Logging;

//using GiveAid.Application.DTOs.Donation;
using GiveAid.Application.Interfaces.Services;
using GiveAid.Domain.Models;
using GiveAid.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GiveAid.Web.Controllers
{
    [Authorize]
    public class DonationController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IDonationService _donationService;
        private readonly IPaymentTransactionService _paymentService;
        private readonly IDonationCauseService _causeService;
        private readonly IEmailService _emailService;
        private readonly IAppLogger<DonationController> _logger;

        public DonationController(
            UserManager<ApplicationUser> userManager,
            IDonationService donationService,
            IDonationCauseService causeService,
            IEmailService emailService,
            IAppLogger<DonationController> logger,
             IPaymentTransactionService paymentService)
        {
            _userManager = userManager;
            _donationService = donationService;
            _causeService = causeService;
            _emailService = emailService;
            _logger = logger;
            _paymentService = paymentService;

        }
        private void ValidateCard(DonationCreateDto dto)
        {
            // Card number regex (Visa, MasterCard, Amex, Discover)
            var cardRegex = @"^(?:4[0-9]{12}(?:[0-9]{3})?|5[1-5][0-9]{14}|3[47][0-9]{13}|6(?:011|5[0-9]{2})[0-9]{12})$";
            if (!System.Text.RegularExpressions.Regex.IsMatch(dto.Payment.CardNumber, cardRegex))
                throw new Exception("Invalid card number.");

            // CVV 3 or 4 digits
            if (!System.Text.RegularExpressions.Regex.IsMatch(dto.Payment.CVV, @"^\d{3,4}$"))
                throw new Exception("Invalid CVC.");

            // Expiry date must be in the future
            //if (dto.Payment.ExpiryDate < DateTime.UtcNow)
            //    throw new Exception("Card has expired.");

            // Cardholder name only letters
            if (!System.Text.RegularExpressions.Regex.IsMatch(dto.Payment.CardHolderName, @"^[A-Za-z]+(?: [A-Za-z]+)*$"))
                throw new Exception("Invalid card holder name.");
        }


        private void ValidateExpiry(string expiry)
        {
            if (string.IsNullOrWhiteSpace(expiry))
                throw new Exception("Expiry date is required.");

            // Expect MM/YY
            var parts = expiry.Split('/');
            if (parts.Length != 2)
                throw new Exception("Expiry must be in MM/YY format.");

            if (!int.TryParse(parts[0], out int month) ||
                !int.TryParse(parts[1], out int year))
                throw new Exception("Invalid expiry date.");

            if (month < 1 || month > 12)
                throw new Exception("Invalid expiry month.");

            // Convert 2-digit year → 4-digit year
            year += (year < 100) ? 2000 : 0;

            // Card expiry is valid until the END of the month
            var expiryMonth = new DateTime(year, month, 1);

            // Compare only month/year, ignore day
            var now = DateTime.UtcNow;
            var currentMonth = new DateTime(now.Year, now.Month, 1);

            // Your rule: allow up to 2 months grace
            var threshold = currentMonth.AddMonths(-2);

            if (expiryMonth < threshold)
                throw new Exception("Card has expired.");
        }


        // GET: show donation form
        [HttpGet]
        public async Task<IActionResult> Donate(int? causeId)
        {
            var causes = await _causeService.GetActiveAsync();

            if (causes == null || !causes.Any())
                return BadRequest("No donation causes available.");

                var selectedCause = causeId.HasValue
                    ? causes.FirstOrDefault(c => c.Id == causeId.Value)
                    : causes.First();

            var dto = new DonationCreateDto
            {
                CauseId = selectedCause.Id,
                AvailableCauses = causes.ToList(),
                AvailableAmounts = new List<decimal> { 5, 10, 20, 50, 100, 250, 500 }
            };


            _logger.LogWarning("No donation causes available.");
            return View(dto);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Donate(DonationCreateDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            try
            {
                try
                {
                    ValidateExpiry(dto.Payment.ExpiryDate);
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("Payment.ExpiryDate", ex.Message);
                    return View(dto);
                }


                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                    return Unauthorized();

                var cause = await _causeService.GetByIdAsync(dto.CauseId);
                if (cause == null)
                {
                    ModelState.AddModelError("", "Donation cause not found.");
                    return View(dto);
                }

                // ==========================
                // 1. Validate card on server
                // ==========================
                try
                {
                    ValidateCard(dto); // your private method
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                    return View(dto);
                    //return View("Donate","Donation");
                }

                // ==========================
                // 2. Simulate payment
                // ==========================
                bool paymentSuccess = true; // simulate successful payment
                string paymentError = null;

                if (!paymentSuccess)
                {
                    ModelState.AddModelError("", paymentError ?? "Payment failed.");
                    return View(dto);
                }

                // ==========================
                // 3. Save donation
                // ==========================
                var donation = new Donation
                {
                    Price = dto.Amount,
                    UserId = user.Id,
                    CauseId = dto.CauseId,
                    PaymentMethod = "Card",
                    TransactionId = Guid.NewGuid().ToString() // unique transaction id
                };
                await _donationService.CreateAsync(donation);

                // ==========================
                // 4. Save payment transaction (mask sensitive info)
                // ==========================
                var payment = new PaymentTransaction
                {
                    DonationId = donation.Id,
                    UserId = user.Id,
                    Amount = donation.Price,
                    Status = "Success",
                    Method = "Card",
                    CardHolderName = dto.Payment.CardHolderName,
                    CardNumber = "XXXX-XXXX-XXXX-" + dto.Payment.CardNumber[^4..], // last 4 digits
                    CVV = null, // never store CVV
                    //Expiry = dto.Payment.ExpiryDate.ToString("MM/yy")
                    Expiry = dto.Payment.ExpiryDate
                };
                await _paymentService.CreateAsync(payment, user.Email, cause.Name);

                // ==========================
                // 5. Send donation receipt email
                // ==========================
                await _emailService.SendDonationReceiptEmailAsync(
                    user.Email,
                    donation.Price.ToString("C"),
                    cause.Name
                );

                // ==========================
                // 6. Show success message
                // ==========================
                TempData["ModalType"] = "success";
                TempData["ModalTitle"] = "Donation Successful";
                TempData["ModalMessage"] = "Thank you for your generosity. Your donation will make a real impact.";
                return RedirectToAction("Donate", "Donation");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Donation processing error email:{Email}");
                return RedirectToAction("ServerError", "Error");
                //return Content(ex.ToString());
            }
        }

    }
}
