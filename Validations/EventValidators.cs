using FluentValidation;
using MiniEventTicketing.ViewModels.Event;

namespace MiniEventTicketing.Validations;

public class EventCreateValidator : AbstractValidator<EventCreateViewModel>
{
    public EventCreateValidator()
    {
        RuleFor(x => x.Title).NotEmpty().WithMessage("Vui lòng nhập tiêu đề").MaximumLength(300);
        RuleFor(x => x.VenueId).NotEmpty().WithMessage("Vui lòng chọn địa điểm");
        RuleFor(x => x.StartDate).NotEmpty().WithMessage("Vui lòng nhập ngày bắt đầu")
            .GreaterThanOrEqualTo(DateTime.Today).WithMessage("Ngày bắt đầu sự kiện không được trong quá khứ.");
        RuleFor(x => x.EndDate).NotEmpty().WithMessage("Vui lòng nhập ngày kết thúc")
            .GreaterThan(x => x.StartDate).WithMessage("Ngày kết thúc phải lớn hơn ngày bắt đầu.");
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
