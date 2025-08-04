
using Domain.Entities.Microservice;
using Domain.Interfaces.Microservice;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MongoInfrastructure.Collections;

namespace MongoInfrastructure.Queries;

internal class ConfigQueryInfrastructure : IMicroserviceConfigQuery
{
    private readonly IMongoCollection<MicroserviceConfigs> _db;

    public ConfigQueryInfrastructure(IOptions<MongodbContext> dbMongo)
    {
        var mongoClient = new MongoClient(dbMongo.Value.ConnectionString);
        var mongoDatabase = mongoClient.GetDatabase(dbMongo.Value.DatabaseName);
        _db = mongoDatabase.GetCollection<MicroserviceConfigs>(MongoCollection.MICROSERVICE_CONFIG);
    }

    public Task<MicroserviceConfigEntity> GetConfigByChannelAsync(string channelId)
    {
        throw new NotImplementedException();
    }
}
