using Application.Ports;
using Domain.Entities.Microservice;
using Domain.Interfaces.Microservice;

namespace Application.Usecases.LoggerCase;

public class ErrorUsecase : IErrorPort
{
    private readonly IMicroserviceTrackingCommand _errorCommand;

    public ErrorUsecase(IMicroserviceTrackingCommand errorCommand)
    {
        _errorCommand = errorCommand;
    }

    public async Task SaveErrorAsync(string indexKey, MicroserviceErrorEntity microserviceError)
    {
        await _errorCommand.SaveErrorAsync(indexKey, microserviceError);
    }
}
