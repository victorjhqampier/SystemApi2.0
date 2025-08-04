using Domain.Exceptions;
using FluentValidation;

namespace Application.Adapters.Requests;

public class HeaderRequestAdapter
{
    public string? userIdentity { set; get; }
}

public class HeaderRequestAdapterValidator : AbstractValidator<HeaderRequestAdapter>
{
    public HeaderRequestAdapterValidator()
    {
        RuleFor(x => x.userIdentity)
            .NotEmpty().WithMessage(MessageException.GetErrorByCode(21002)).WithErrorCode("21002")
            .MinimumLength(5).WithMessage(MessageException.GetErrorByCode(21004)).WithErrorCode("21004")
            .MaximumLength(42).WithMessage(MessageException.GetErrorByCode(21005)).WithErrorCode("21005");
    }
}