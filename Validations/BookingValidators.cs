using FluentValidation;
using MiniEventTicketing.ViewModels.Booking;

namespace MiniEventTicketing.Validations;

public class BookingCreateValidator : AbstractValidator<BookingCreateViewModel>
{
    public BookingCreateValidator()
    {
        RuleFor(x => x.EventId).NotEmpty().WithMessage("Vui lòng chọn sự kiện")
            .NotEqual(Guid.Empty).WithMessage("Vui lòng chọn sự kiện hợp lệ.");
        RuleFor(x => x.TicketTypeId).NotEmpty().WithMessage("Vui lòng chọn loại vé")
            .NotEqual(Guid.Empty).WithMessage("Vui lòng chọn loại vé hợp lệ.");
        RuleFor(x => x.Quantity).InclusiveBetween(1, 10).WithMessage("Số lượng vé từ 1 đến 10");
    }
}
