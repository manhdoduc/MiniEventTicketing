using MiniEventTicketing.Models;

namespace MiniEventTicketing.Interfaces;

public interface IVenueRepository
{
    IQueryable<Venue> GetQueryable();
    Task<IEnumerable<Venue>> GetAllAsync();
    Task<Venue?> GetByIdAsync(Guid id);
    Task AddAsync(Venue venue);
    Task UpdateAsync(Venue venue);
    Task DeleteAsync(Venue venue);
}
