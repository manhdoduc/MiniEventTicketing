using MiniEventTicketing.ViewModels.Auth;

namespace MiniEventTicketing.Interfaces.Services;
public interface IAuthService
{
    Task<bool> LoginAsync(LoginUserViewModel loginDto);
    Task<bool> RegisterAsync(RegisterUserViewModel registerUserDto);
    Task<bool> LogoutAsync();
}

