using Domain.Containers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SystemWorkerServices.Commands;

namespace SystemWorkerServices;

public static class SystemWorkerSetting
{
    public static void AddQueueWorkerServices(this IServiceCollection services)
    {
        // Hosted Services
        services.AddHostedService<EventListenerService>();
    }
}
