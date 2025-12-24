using GiveAid.Application.DTOs.Auth;
using GiveAid.Application.Interfaces.Logging;
using GiveAid.Application.Interfaces.Services;
using GiveAid.Domain.Models;
using GiveAid.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace GiveAid.Web.Controllers
{
    public class AuthController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IEmailService _emailService;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _config;
        private readonly IAppLogger<AuthController> _logger;

        public AuthController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IEmailService emailService,
            RoleManager<IdentityRole> roleManager,
            IConfiguration config,
            IAppLogger<AuthController> logger
            )
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
            _roleManager = roleManager;
            _config = config;
            _logger = logger;
        }

        // ------------------------- REGISTER -----------------------------
        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(RegisterDto model)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Register failed. ModelState invalid for Email: {email}", model.Email);
                return View(model);
            }

            // CUSTOM CHECK: Email already exists
            var existingUser = await _userManager.FindByEmailAsync(model.Email);
            if (existingUser != null)
            {
                _logger.LogWarning("Register attempt blocked. Email already exists: {email}", model.Email);
                ModelState.AddModelError("Email", "This email already exists.");
                return View(model);
            }

            // Ensure roles exist
            if (!await _roleManager.RoleExistsAsync("Admin"))
            {
                _logger.LogInformation("Admin role not found. Creating role...");
                await _roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            if (!await _roleManager.RoleExistsAsync("User"))
            {
                _logger.LogInformation("User role not found. Creating role...");
                await _roleManager.CreateAsync(new IdentityRole("User"));
            }

            var user = new ApplicationUser
            {
                FullName = model.FullName,
                Email = model.Email,
                UserName = model.Email
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                _logger.LogWarning("User registration failed for Email: {email}. Errors: {errors}",
                    model.Email,
                    string.Join(", ", result.Errors.Select(e => e.Description)));

                foreach (var err in result.Errors)
                    ModelState.AddModelError("", err.Description);

                return View(model);
            }


            _logger.LogInformation("New user registered successfully. Email: {email}", model.Email);

            await _userManager.AddToRoleAsync(user, "User");

            _logger.LogInformation("Role 'User' assigned to Email: {email}", model.Email);

            bool emailRequired = _config.GetSection("AccountSettings").GetValue<bool>("RequireEmailConfirmation");

            try
            {

            if (emailRequired)
            {
                var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                var link = Url.Action("ConfirmEmail", "Auth",
                    new { userId = user.Id, token = token },
                    Request.Scheme);

                await _emailService.SendAccountConfirmationEmailAsync(model.Email, link);

                _logger.LogInformation("Email confirmation sent to: {email}", model.Email);


                TempData["success"] = "Account created! Please check your email.";
                return RedirectToAction("Login");
            }

            _logger.LogInformation("Registration completed without email confirmation for: {email}", model.Email);
            TempData["success"] = "Account created! Please login.";
            return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error for internet issue or maybe connection databse: {email}", model.Email);
                return RedirectToAction("ServerError", "Error");
            }
        }


        // ------------------------- CONFIRM EMAIL -----------------------------
        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {

            try
            {

                if (userId == null || token == null)
                {
                    _logger.LogWarning("Email confirmation failed. Missing userId or token.");
                    return BadRequest();
                }

                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)

                {
                    _logger.LogWarning("Email confirmation failed. User not found for userId: {userId}", userId);
                    return NotFound();
                }


                var result = await _userManager.ConfirmEmailAsync(user, token);

                if (result.Succeeded)
                {
                    _logger.LogInformation("Email confirmed successfully for user: {email}", user.Email);
                    TempData["success"] = "Email confirmed! You can now login.";
                    return RedirectToAction("Login");
                }
                _logger.LogWarning("Email confirmation token invalid or expired for user: {email}", user.Email);
                return BadRequest("Email confirmation failed.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Email confirmation failed for userId: {userId}", userId);
                return RedirectToAction("ServerError", "Error");
            }

        }

        // ------------------------- LOGIN -----------------------------
        [HttpGet]
        public IActionResult Login()
        {
            _logger.LogInformation("Login page visited.");
            return View();
        }



        [HttpPost]
        public async Task<IActionResult> Login(LoginDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {


                var user = await _userManager.FindByEmailAsync(model.Email);

                if (user == null)
                {
                    _logger.LogWarning("Invalid Login Attempt. User not Found email: {email}", model.Email);
                    ModelState.AddModelError("", "Invalid credentials.");
                    return View(model);
                }

                bool emailRequired = _config.GetSection("AccountSettings")
                                            .GetValue<bool>("RequireEmailConfirmation");

                if (emailRequired && !await _userManager.IsEmailConfirmedAsync(user))
                {
                    _logger.LogWarning("Login Blocked. Email not Confirm. email: {email}", model.Email);
                    ModelState.AddModelError("", "Please confirm your email before logging in.");
                    return View(model);
                }

                var result = await _signInManager.PasswordSignInAsync(
                    model.Email, model.Password, model.RememberMe, false);

                if (!result.Succeeded)
                {
                    _logger.LogWarning("Invalid Login Attempt. Wrong Password. email: {email}", model.Email);
                    ModelState.AddModelError("", "Invalid login attempt.");
                    return View(model);
                }

                // Handle Role Redirect
                if (await _userManager.IsInRoleAsync(user, "Admin"))
                {
                    _logger.LogInformation("Admin Login Successful email: {email}", model.Email);
                    return RedirectToAction("Index", "Dashboard", new { area = "Admin" });

                }
                // default user redirect
                _logger.LogInformation("User Login Successful email: {email}", model.Email);
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Login failed due to exception for email: {email}", model.Email);
                return RedirectToAction("ServerError", "Error");
            }


        }

        // ------------------------- LOGOUT -----------------------------
        public async Task<IActionResult> Logout()
        {
            //var model = await LoginDto;
            _logger.LogInformation("User Logout succesfull. email: ");
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }


        // ------------------------- FORGOT PASSWORD FORM -----------------------------
        [HttpGet]
        public IActionResult ForgotPassword() => View();

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordRequestDto model)
        {
            _logger.LogInformation("ForgotPassword request started for email: {Email}", model.Email);
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("ForgotPassword model validation failed for email: {Email}", model.Email);
                return View(model);
            }
            try
            {

                var user = await _userManager.FindByEmailAsync(model.Email);

                if (user == null)
                {
                    _logger.LogWarning("User not found for ForgotPassword: {Email}", model.Email);
                    // Show visible error that email does NOT exist
                    ModelState.AddModelError("Email", "This User does not exist.");
                    return View(model);   // Return to same page showing validation error
                }

                _logger.LogInformation("Generating reset token for email: {Email}", model.Email);

                // Email exists → proceed to send link
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);

                var resetLink = Url.Action("ResetPassword", "Auth", new
                {
                    userId = user.Id,
                    token = token
                }, Request.Scheme);

                _logger.LogInformation("Reset link generated for {Email}", model.Email);

                try
                {
                    await _emailService.SendForgotPasswordEmailAsync(model.Email, resetLink);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to send password reset email to: {Email}", model.Email);
                }


                TempData["success"] = "Password reset link has been sent to your email.";
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ForgotPassword failed for email: {Email}", model.Email);
                return RedirectToAction("ServerError", "Error");
            }
        }


        //THIS METHOD IS NOT SHOWING USER EXIST OR NOT MORE SECURE BUT RISKY
        //[HttpPost]
        //public async Task<IActionResult> ForgotPassword(ForgotPasswordRequestDto model)
        //{
        //    if (!ModelState.IsValid) return View(model);

        //    var user = await _userManager.FindByEmailAsync(model.Email);
        //    if (user == null)
        //    {
        //        // Do not reveal email existence
        //        TempData["success"] = "If your email exists, a reset link has been sent.";
        //        return RedirectToAction("Login");
        //    }

        //    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        //    var resetLink = Url.Action("ResetPassword", "Auth", new
        //    {
        //        userId = user.Id,
        //        token = token
        //    }, Request.Scheme);

        //    await _emailService.SendForgotPasswordEmailAsync(model.Email, resetLink);

        //    TempData["success"] = "If your email exists, a reset link has been sent.";
        //    return RedirectToAction("Login");
        //}

        // ------------------------- RESET PASSWORD FORM -----------------------------
        [HttpGet]
        public IActionResult ResetPassword(string userId, string token)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(token))
                return BadRequest();

            var model = new ResetPasswordDto
            {
                UserId = userId,
                Token = token
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto model)
        {
            if (!ModelState.IsValid) return View(model);


            try
            {

                var user = await _userManager.FindByIdAsync(model.UserId);
                if (user == null) return NotFound();

                var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors)
                        ModelState.AddModelError("", error.Description);

                    return View(model);
                }

                TempData["success"] = "Password reset successfully! You can now login.";
                return RedirectToAction("Login");


            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ResetPassword failed for userId: {UserId}", model.UserId);
                return RedirectToAction("ServerError", "Error");
            }
        }

    }
}
