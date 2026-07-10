namespace MiniEventTicketing.ViewModels.Trash;

public class TrashEventViewModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string EventCode { get; set; } = string.Empty;
    public string VenueName { get; set; } = string.Empty;
    public DateTime? DeletedAt { get; set; }
}
