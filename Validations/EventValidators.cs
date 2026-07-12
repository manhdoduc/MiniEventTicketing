using FluentValidation;
using MiniEventTicketing.Interfaces.Repositories;
using MiniEventTicketing.Interfaces.Services;
using MiniEventTicketing.ViewModels.Event;

namespace MiniEventTicketing.Validations;

public class EventCreateValidator : AbstractValidator<EventCreateViewModel>
{
    private readonly IVenueService _venueService;

    public EventCreateValidator(IVenueService venueService)
    {
        _venueService = venueService;

        RuleFor(x => x.Title).NotEmpty().WithMessage("Vui lòng nhập tiêu đề").MaximumLength(300);
        RuleFor(x => x.VenueId).NotEmpty().WithMessage("Vui lòng chọn địa điểm");
        RuleFor(x => x.StartDate).NotEmpty().WithMessage("Vui lòng nhập ngày bắt đầu")
            // So sánh theo .Date để tránh lệch giờ (UTC vs local). Chỉ cần ngày bắt đầu >= hôm nay.
            .Must(date => date.Date >= DateTime.UtcNow.Date).WithMessage("Ngày bắt đầu sự kiện không được trong quá khứ.");
        RuleFor(x => x.EndDate).NotEmpty().WithMessage("Vui lòng nhập ngày kết thúc")
            .GreaterThan(x => x.StartDate).WithMessage("Ngày kết thúc phải lớn hơn ngày bắt đầu.");

        RuleFor(x => x.TicketTypes)
            .NotEmpty().WithMessage("Vui lòng thêm ít nhất một loại vé cho sự kiện.");

        RuleFor(x => x)
            .Custom((model, context) =>
            {
                if (model.VenueId == Guid.Empty || model.TicketTypes == null || !model.TicketTypes.Any())
                    return;

                // ASP.NET auto-validation không hỗ trợ async, dùng sync call
                var venue = _venueService.GetByIdAsync(model.VenueId).GetAwaiter().GetResult();
                if (venue != null)
                {
                    var totalTicketSeats = model.TicketTypes.Sum(t => t.TotalSeats);
                    if (totalTicketSeats > venue.TotalSeats)
                    {
                        context.AddFailure(string.Empty, $"Tổng số lượng vé phát hành ({totalTicketSeats}) vượt quá sức chứa của địa điểm ({venue.TotalSeats}).");
                    }
                }
            });
    }
}

public class EventUpdateValidator : AbstractValidator<EventUpdateViewModel>
{
    public EventUpdateValidator()
    {
        RuleFor(x => x.Title).NotEmpty().WithMessage("Vui lòng nhập tiêu đề").MaximumLength(300);
        RuleFor(x => x.VenueId).NotEmpty().WithMessage("Vui lòng chọn địa điểm");
        RuleFor(x => x.StartDate).NotEmpty().WithMessage("Vui lòng nhập ngày bắt đầu");
        RuleFor(x => x.EndDate).NotEmpty().WithMessage("Vui lòng nhập ngày kết thúc")
            .GreaterThan(x => x.StartDate).WithMessage("Ngày kết thúc phải lớn hơn ngày bắt đầu.");
    }
}
