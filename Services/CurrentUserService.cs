using MiniEventTicketing.Interfaces;
using System.Security.Claims;

namespace MiniEventTicketing.Services;

public class CurrentUserServices(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    // ── DEMO FALLBACK (xóa khi làm login thật) ────────────────────────────────

    private static readonly Guid DemoUserId = Guid.Parse("3BA43D62-5360-4A30-A29A-D3F2BB371CC2");

    public Guid UserId
    {
        get
        {
            var parsed = Guid.TryParse(
                httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value,
                out var id);
            // Nếu chưa đăng nhập → dùng DemoUserId để test
            return parsed && id != Guid.Empty ? id : DemoUserId;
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