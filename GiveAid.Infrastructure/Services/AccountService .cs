using GiveAid.Application.DTOs.Auth;
using GiveAid.Application.Interfaces.Services;
using GiveAid.Domain.Models;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Infrastructure.Services
{
    // Infrastructure/Services/AccountService.cs
    public class AccountService : IAccountService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IImageService _imageService;


        public AccountService(UserManager<ApplicationUser> userManager, IImageService imageService)
        {
            _userManager = userManager;
            _imageService = imageService;
        }


        public async Task UpdateProfileAsync(string userId, UpdateProfileDto dto)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) throw new Exception("User not found");

            user.FullName = dto.FullName;
            user.PhoneNumber = dto.PhoneNumber;
            user.Address = dto.Address;

            if (dto.ProfileImage != null)
            {
                var imageResult = await _imageService.UploadAsync(
                    dto.ProfileImage,
                    "users"
                );

                user.ProfileImageUrl = imageResult;
            }

            await _userManager.UpdateAsync(user);
        }

        //public async Task UpdateProfileAsync(string userId, UpdateProfileDto dto)
        //{
        //    var user = await _userManager.FindByIdAsync(userId);
        //    if (user == null) throw new Exception("User not found");

        //    user.FullName = dto.FullName;
        //    user.PhoneNumber = dto.PhoneNumber;
        //    user.Address = dto.Address;

        //    await _userManager.UpdateAsync(user);
        //}

        public async Task ChangePasswordAsync(string userId, ChangePasswordDto dto)
        {
            if (dto.NewPassword != dto.ConfirmPassword)
                throw new Exception("Passwords do not match");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) throw new Exception("User not found");

            var result = await _userManager.ChangePasswordAsync(
                user,
                dto.CurrentPassword,
                dto.NewPassword
            );

            if (!result.Succeeded)
                throw new Exception(result.Errors.First().Description);
        }
    }

}
