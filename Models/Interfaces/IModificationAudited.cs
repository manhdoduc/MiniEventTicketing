namespace MiniEventTicketing.Models.Interfaces;

public interface IModificationAudited
{
    DateTime? UpdatedAt { get; set; }
    Guid? UpdatedBy { get; set; }
}
