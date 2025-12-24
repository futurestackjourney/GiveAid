using GiveAid.Application.DTOs.Auth;
using GiveAid.Application.Interfaces.Logging;
using GiveAid.Application.Interfaces.Services;
using GiveAid.Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GiveAid.Web.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly IAccountService _accountService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IAppLogger<AuthController> _logger;

        public AccountController(
            IAccountService accountService,
            UserManager<ApplicationUser> userManager,
            IAppLogger<AuthController> logger)
        {
            _accountService = accountService;
            _userManager = userManager;
            _logger = logger;
        }

        //Profile Get
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Auth");

            return View(new UpdateProfileDto
            {
                FullName = user.FullName,
                PhoneNumber = user.PhoneNumber,
                Address = user.Address,
                ExistingImageUrl = user.ProfileImageUrl
            });
        }

        //Prolile Post
        [HttpPost]
        public async Task<IActionResult> Profile(UpdateProfileDto dto)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Auth");

            // Validate model (regex only)
            if (!ModelState.IsValid)
            {
                dto.ExistingImageUrl = user.ProfileImageUrl;
                _logger.LogWarning("Profile update failed. ModelState invalid for Email: {email}", user.Email);
                return View(dto);
            }

            await _accountService.UpdateProfileAsync(user.Id, dto);

            TempData["ModalType"] = "success";
            TempData["ModalTitle"] = "Profile Updated";
            TempData["ModalMessage"] = "Your profile has been updated successfully.";
            _logger.LogInformation("Profile updated Successful email: {email}", user.Email);
            return RedirectToAction(nameof(Profile));
        }

        //Change Password Get
        [HttpGet]
        public IActionResult ChangePassword() => View();


        //Change Password Post
        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Auth");

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Password change failed. Wrong Password. email: {email}", user.Email);
                return View(dto);
            }
            try
            {
                await _accountService.ChangePasswordAsync(user.Id, dto);

                TempData["ModalType"] = "success";
                TempData["ModalTitle"] = "Password Changed";
                TempData["ModalMessage"] = "Your Password has been changed successfully.";
                _logger.LogInformation("Password changed Successful email: {email}", user.Email);
                return RedirectToAction(nameof(ChangePassword));
            }
            catch (Exception ex)
            {
                TempData["ModalType"] = "error";
                TempData["ModalTitle"] = "Incorect Passowrd";
                TempData["ModalMessage"] = "Your Old Password is incorrect please try again later.";
                _logger.LogError(ex, "Incorect old password or  failed due to exception for email: {email}", user.Email);
                return RedirectToAction("ChangePassword", "Account");

            }
        }
    }
}
