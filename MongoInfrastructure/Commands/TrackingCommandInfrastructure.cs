using Domain.Entities.Microservice;
using Domain.Interfaces.Microservice;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MongoInfrastructure.Collections;

namespace MongoInfrastructure.Commands;

internal class TrackingCommandInfrastructure : IMicroserviceTrackingCommand
{
    private readonly IMongoCollection<MicroserviceErrors> _db;
    private readonly ILogger<TrackingCommandInfrastructure> _logger;

    public TrackingCommandInfrastructure(IOptions<MongodbContext> dbMongo, ILogger<TrackingCommandInfrastructure> logger)
    {
        var mongoClient = new MongoClient(dbMongo.Value.ConnectionString);
        var mongoDatabase = mongoClient.GetDatabase(dbMongo.Value.DatabaseName);
        _db = mongoDatabase.GetCollection<MicroserviceErrors>(MongoCollection.MICROSERVICE_ERROR);
        _logger = logger;
    }

    public async Task SaveErrorAsync(string indexKey, MicroserviceErrorEntity microserviceError)
    {
        try
        {
            var errorDocument = new MicroserviceErrors
            {
                IndexKey = indexKey,
                ChannelId = microserviceError.ChannelId,
                RequestHeaders = microserviceError.RequestHeaders,
                RequestEndpoint = microserviceError.RequestEndpoint,
                RequestPayload = microserviceError.RequestPayload,
                ErrorCode = microserviceError.ErrorCode.ToString(),
                ErrorMessage = microserviceError.ErrorMessage,
                ErrorStackTrace = microserviceError.ErrorStackTrace,
                ErrorExceptionType = microserviceError.ExceptionType,
                Status = false, // Error status
                Timestamp = microserviceError.Timestamp
            };

            await _db.InsertOneAsync(errorDocument);
        }
        catch
        {
            _logger.LogError("Error saving microservice error with index key {IndexKey}", indexKey);
        }
    }

    public Task SaveEventAsync(MicroserviceApiEventEntity microserviceEvent)
    {
        throw new NotImplementedException();
    }
}
