using MiniEventTicketing.Interfaces.Repositories;
using MiniEventTicketing.Interfaces.Services;
using System.Security.Claims;

namespace MiniEventTicketing.Services;

public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    public Guid UserId
    {
        get
        {
            var parsed = Guid.TryParse(
                httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value,
                out var id);

            return parsed ? id : Guid.Empty;
        }
    }

    // Tên đăng nhập (UserName hoặc Email tùy bạn cấu hình) luôn nằm ở ClaimTypes.Name
    public string Email => httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Name)?.Value
        ?? string.Empty;

    // MẸO: Vì bạn đang làm bài toán Quản trị Event và đã tự làm thêm trường FullName, 
    // Bạn hoàn toàn có thể lấy thêm cả FullName ra ở đây nếu lúc đăng nhập bạn có ép nó vào Claim!
    public string FullName => httpContextAccessor.HttpContext?.User?.FindFirst("FullName")?.Value
        ?? string.Empty;
}