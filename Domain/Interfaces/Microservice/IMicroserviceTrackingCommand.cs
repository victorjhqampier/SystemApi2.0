using Domain.Entities.Microservice;

namespace Domain.Interfaces.Microservice;

public interface IMicroserviceTrackingCommand
{
    public Task SaveErrorAsync(string indexKey, MicroserviceErrorEntity microserviceError);
    public Task SaveEventAsync(MicroserviceApiEventEntity microserviceEvent);
}
