using FluentValidation;
using MiniEventTicketing.Interfaces.Repositories;
using MiniEventTicketing.Interfaces.Services;
using MiniEventTicketing.ViewModels.Event;

namespace MiniEventTicketing.Validations;

public class EventCreateValidator : AbstractValidator<EventCreateViewModel>
{
    public EventCreateValidator()
    {
        RuleFor(x => x.Title).NotEmpty().WithMessage("Vui lòng nhập tiêu đề").MaximumLength(300);
        RuleFor(x => x.VenueId).NotEmpty().WithMessage("Vui lòng chọn địa điểm");
        RuleFor(x => x.StartDate).NotEmpty().WithMessage("Vui lòng nhập ngày bắt đầu")
            // So sánh theo .Date để tránh lệch giờ (UTC vs local). Chỉ cần ngày bắt đầu >= hôm nay.
            .Must(date => date.Date >= DateTime.UtcNow.Date).WithMessage("Ngày bắt đầu sự kiện không được trong quá khứ.");
        RuleFor(x => x.EndDate).NotEmpty().WithMessage("Vui lòng nhập ngày kết thúc")
            .GreaterThan(x => x.StartDate).WithMessage("Ngày kết thúc phải lớn hơn ngày bắt đầu.");

        RuleFor(x => x.TicketTypes)
            .NotEmpty().WithMessage("Vui lòng thêm ít nhất một loại vé cho sự kiện.");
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
