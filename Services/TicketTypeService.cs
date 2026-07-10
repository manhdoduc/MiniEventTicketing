using Microsoft.Extensions.Logging;
using MiniEventTicketing.Interfaces.Repositories;
using MiniEventTicketing.Interfaces.Services;
using MiniEventTicketing.ViewModels.Event;

namespace MiniEventTicketing.Services;

public class TicketTypeService(
    ITicketTypeRepository ticketTypeRepository, 
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUser,
    ILogger<TicketTypeService> logger) : ITicketTypeService
{
    public async Task<AdjustStockViewModel?> GetAdjustStockViewModelAsync(Guid ticketTypeId)
    {
        var ticketType = await ticketTypeRepository.GetTicketTypeByIdAsync(ticketTypeId);
        if (ticketType == null) return null;

        return new AdjustStockViewModel
        {
            TicketTypeId = ticketType.Id,
            EventId = ticketType.EventId,
            EventTitle = ticketType.Event?.Title ?? string.Empty,
            TicketTypeName = ticketType.Name,
            CurrentTotalSeats = ticketType.TotalSeats,
            CurrentAvailableSeats = ticketType.AvailableSeats,
            AdjustAmount = 0,
            RowVersion = ticketType.RowVersion
        };
    }

    public async Task<bool> AdjustStockAsync(AdjustStockViewModel model)
    {
        var ticketType = await ticketTypeRepository.GetTicketTypeByIdTrackedAsync(model.TicketTypeId);
        if (ticketType == null) return false;

        if (ticketType.TotalSeats + model.AdjustAmount < 0)
        {
            throw new InvalidOperationException("Tổng số lượng ghế sau khi điều chỉnh không được nhỏ hơn 0.");
        }
        
        if (ticketType.AvailableSeats + model.AdjustAmount < 0)
        {
            throw new InvalidOperationException("Số lượng ghế khả dụng sau khi điều chỉnh không được nhỏ hơn 0.");
        }

        // Validate Venue Capacity
        if (ticketType.Event?.Venue != null && model.AdjustAmount > 0)
        {
            var venueCapacity = ticketType.Event.Venue.TotalSeats;
            var currentTotalTicketSeats = ticketType.Event.TicketTypes.Sum(t => t.TotalSeats);
            if (currentTotalTicketSeats + model.AdjustAmount > venueCapacity)
            {
                throw new InvalidOperationException($"Điều chỉnh vượt quá sức chứa. Tổng số vé: {currentTotalTicketSeats + model.AdjustAmount}, Sức chứa địa điểm: {venueCapacity}");
            }
        }

        ticketType.TotalSeats += model.AdjustAmount;
        ticketType.AvailableSeats += model.AdjustAmount;

        try
        {
            ticketTypeRepository.UpdateTicketType(ticketType, model.RowVersion);
            await unitOfWork.SaveChangesAsync();
            logger.LogInformation("User {UserId} adjusted stock for TicketType {TicketTypeId}. Change: {ChangeAmount}, New Total: {TotalSeats}, New Available: {AvailableSeats}", 
                currentUser.UserId, ticketType.Id, model.AdjustAmount, ticketType.TotalSeats, ticketType.AvailableSeats);
        }
        catch (Microsoft.EntityFrameworkCore.DbUpdateConcurrencyException)
        {
            logger.LogWarning("User {UserId} attempted to adjust stock for TicketType {TicketTypeId} but it was modified by another user.", currentUser.UserId, ticketType.Id);
            throw new InvalidOperationException("Thông tin vé đã bị thay đổi bởi người dùng khác. Vui lòng tải lại trang và thử lại.");
        }

        return true;
    }
}
