using Application.Adapters.Example;
using Application.Adapters.Requests;
using Application.Helpers;
using Application.Ports;

namespace Application.Usecases.ExampleCase;

public class ExampleUsecase : IExamplePort
{
    async public Task<RetrieveExampleAdapter> ShowExampleAsync(HeaderRequestAdapter header, RequestSettingUserAdapter body)
    {
        var arrValidation = ExampleUsecaseValid.ValidExampleHeader(header);
        if (arrValidation.Any())
        {
            return EasyResponseBianHelper.EasyErrorRespond<RetrieveExampleAdapter>(arrValidation);
        }

        return EasyResponseBianHelper.EasySuccessRespond<RetrieveExampleAdapter>(new RetrieveExampleResponse
        {
            data = $"Hello World! {body.Name}"
        });
    }
}
