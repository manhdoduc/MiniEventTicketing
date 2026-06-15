using Microsoft.AspNetCore.Identity;
using MiniEventTicketing.Enums;
using MiniEventTicketing.Interfaces;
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

            // PasswordSignInAsync để Identity tự động 
            // tạo Session Cookie và đính vào HTTP Response Header cho trình duyệt.
            var result = await signInManager.PasswordSignInAsync(
                user.Email!,
                loginUser.Password,
                isPersistent: false, // true nếu muốn chức năng "Remember me" (ghi nhớ đăng nhập khi tắt trình duyệt)
                lockoutOnFailure: false // true nếu muốn khóa tài khoản nếu nhập sai nhiều lần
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
            return true;
        }
    }
}
