using FluentValidation;
using MiniEventTicketing.ViewModels.Venue;

namespace MiniEventTicketing.Validations;

public class VenueCreateValidator : AbstractValidator<VenueCreateViewModel>
{
    public VenueCreateValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Vui lòng nhập tên địa điểm").MaximumLength(200);
        RuleFor(x => x.Address).NotEmpty().WithMessage("Vui lòng nhập địa chỉ");
        RuleFor(x => x.City).NotEmpty().WithMessage("Vui lòng nhập thành phố");
        RuleFor(x => x.Capacity).GreaterThan(0).WithMessage("Sức chứa phải lớn hơn 0");
        RuleFor(x => x.TotalSeats).GreaterThan(0).WithMessage("Tổng số ghế phải lớn hơn 0")
            .LessThanOrEqualTo(x => x.Capacity).WithMessage("Tổng số ghế không được vượt quá sức chứa của địa điểm.");
    }
}

public class VenueUpdateValidator : AbstractValidator<VenueUpdateViewModel>
{
    public VenueUpdateValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Vui lòng nhập tên địa điểm").MaximumLength(200);
        RuleFor(x => x.Address).NotEmpty().WithMessage("Vui lòng nhập địa chỉ");
        RuleFor(x => x.City).NotEmpty().WithMessage("Vui lòng nhập thành phố");
        RuleFor(x => x.Capacity).GreaterThan(0).WithMessage("Sức chứa phải lớn hơn 0");
        RuleFor(x => x.TotalSeats).GreaterThan(0).WithMessage("Tổng số ghế phải lớn hơn 0")
            .LessThanOrEqualTo(x => x.Capacity).WithMessage("Tổng số ghế không được vượt quá sức chứa của địa điểm.");
    }
}
