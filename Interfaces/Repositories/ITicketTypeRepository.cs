using MiniEventTicketing.Models;

namespace MiniEventTicketing.Interfaces.Repositories;

public interface ITicketTypeRepository
{
    Task<TicketType?> GetTicketTypeByIdAsync(Guid id);
    Task<TicketType?> GetTicketTypeByIdTrackedAsync(Guid id);
    void UpdateTicketType(TicketType ticketType, byte[] originalRowVersion);
}
