namespace MiniEventTicketing.ViewModels.Trash;

public class TrashVenueViewModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public DateTime? DeletedAt { get; set; }
}
