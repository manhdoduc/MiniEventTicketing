namespace MiniEventTicketing.Models.Interfaces;

public interface ICreationAudited
{
    DateTime CreatedAt { get; set; }
    Guid? CreatedBy { get; set; }
}
