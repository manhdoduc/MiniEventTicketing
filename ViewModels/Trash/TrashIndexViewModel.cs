namespace MiniEventTicketing.ViewModels.Trash;

public class TrashIndexViewModel
{
    public IEnumerable<TrashEventViewModel> DeletedEvents { get; set; } = new List<TrashEventViewModel>();
    public IEnumerable<TrashVenueViewModel> DeletedVenues { get; set; } = new List<TrashVenueViewModel>();
}
