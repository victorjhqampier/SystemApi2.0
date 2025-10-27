using Application.Ports;
using Domain.Entities.Microservice;
using Domain.Interfaces.Microservice;

namespace Application.Usecases.LoggerCase;

public class EventUsecase : IErrorPort
{
    private readonly IMicroserviceTrackingCommand _errorCommand;

    public EventUsecase(IMicroserviceTrackingCommand errorCommand)
    {
        _errorCommand = errorCommand;
    }

    public async Task SaveErrorAsync(string indexKey, MicroserviceErrorEntity microserviceError)
    {
        await _errorCommand.SaveErrorAsync(indexKey, microserviceError);
    }

    public Task SaveEventAsync(MicroserviceApiEventEntity microserviceEvent)
    {
        throw new NotImplementedException();
    }
}
