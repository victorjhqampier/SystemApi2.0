using Domain.Containers;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace SystemWorkerServices.Commands;

public class EventListenerService : BackgroundService
{
    private readonly ApiEventContainer _container;
    private readonly ILogger<EventListenerService> _logger;

    public EventListenerService(ApiEventContainer container, ILogger<EventListenerService> logger)
    {
        _container = container;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach ( var myEvent in _container.ReadAllAsync(stoppingToken))
        {
            // Aqui debe llamar a un caso de uso para procesar el evento
            // ***** public Task SaveEventAsync(MicroserviceApiEventEntity microserviceEvent) ****
            _logger.LogWarning("Procesando evento: {EventId}", myEvent.TraceId);
        }
    }
}
