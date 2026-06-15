namespace MiniEventTicketing.Interfaces
{
    public interface ICurrentUserService
    {
        Guid UserId { get; }
        string Email { get; }
        string FullName { get; }
    }
}
