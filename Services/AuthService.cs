using MiniEventTicketing.Common.Constants;
using Microsoft.AspNetCore.Identity;
using MiniEventTicketing.Enums;
using MiniEventTicketing.Interfaces.Repositories;
using MiniEventTicketing.Interfaces.Services;
using MiniEventTicketing.Models;
using MiniEventTicketing.ViewModels.Auth;

namespace MiniEventTicketing.Services
{
    public class AuthService(
        UserManager<ApplicationUser> userManager, 
        SignInManager<ApplicationUser> signInManager) : IAuthService
    {
        public async Task<bool> LoginAsync(LoginUserViewModel loginUser)
        {
            var user = await userManager.FindByEmailAsync(loginUser.Email);
            if (user is null)
                throw new InvalidOperationException("Invalid login attempt");

            // PasswordSignInAsync d? Identity t? d?ng 
            // t?o Session Cookie và dính vào HTTP Response Header cho trình duy?t.
            var result = await signInManager.PasswordSignInAsync(
                user.Email!,
                loginUser.Password,
                isPersistent: false, // true n?u mu?n ch?c nang "Remember me" (ghi nh? dang nh?p khi t?t trình duy?t)
                lockoutOnFailure: false // true n?u mu?n khóa tài kho?n n?u nh?p sai nhi?u l?n
            );

            if (!result.Succeeded)
            {
                throw new InvalidOperationException("Invalid login attempt");
            }

            return true;
        }
        public async Task<bool> LogoutAsync()
        {
            await signInManager.SignOutAsync();
            return true;
        }

        public async Task<bool> RegisterAsync(RegisterUserViewModel registerUser)
        {
            var user = new ApplicationUser
            {
                UserName = registerUser.Email,
                Email = registerUser.Email,
                FullName = registerUser.FullName
            };

            var result = await userManager.CreateAsync(user, registerUser.Password);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException("User registration failed: " + string.Join(", ", result.Errors.Select(e => e.Description)));
            }

            var roleResult = await userManager.AddToRoleAsync(user, RoleNames.User);
            if (!roleResult.Succeeded)
            {
                await userManager.DeleteAsync(user);
                throw new InvalidOperationException(
                    "Failed to assign role: " + string.Join(", ", roleResult.Errors.Select(e => e.Description)));
            }
            return true;

        }
    }
}
