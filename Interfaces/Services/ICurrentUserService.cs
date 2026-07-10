namespace MiniEventTicketing.Interfaces.Services;

public interface ICurrentUserService
{
    Guid UserId { get; }
    string Email { get; }
    string FullName { get; }
}
