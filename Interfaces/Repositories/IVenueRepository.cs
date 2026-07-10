using MiniEventTicketing.Models;

namespace MiniEventTicketing.Interfaces.Repositories;

public interface IVenueRepository
{
    IQueryable<Venue> GetQueryable();
    Task<IEnumerable<Venue>> GetAllAsync();
    Task<Venue?> GetByIdTrackedAsync(Guid id);
    Task<Venue?> GetByIdAsync(Guid id);
    void Add(Venue venue);
    void Update(Venue venue, byte[] originalRowVersion);
    void Delete(Venue venue);
}
