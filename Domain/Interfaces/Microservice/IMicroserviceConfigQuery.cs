using Domain.Entities.Microservice;

namespace Domain.Interfaces.Microservice;

public interface IMicroserviceConfigQuery
{
    public Task<MicroserviceConfigEntity> GetConfigByChannelAsync(string channelId);
}
