using Application.Adapters.Internals;
using Application.Adapters.Requests;
using FluentValidation.Results;

namespace Application.Usecases.ExampleCase;

public static class ExampleUsecaseValid
{
    public static List<BianErrorInternalAdapter> ValidExampleHeader(HeaderRequestAdapter input)
    {
        ValidationResult valResult = new HeaderRequestAdapterValidator().Validate(input);

        if (!valResult.IsValid)
        {
            return valResult.Errors.Select(x => new BianErrorInternalAdapter
            {
                Message = $"{x.ErrorMessage} in header {x.PropertyName}",
                Status_code = x.ErrorCode
            })
            .ToList();
        }
        return new List<BianErrorInternalAdapter>();
    }
}
