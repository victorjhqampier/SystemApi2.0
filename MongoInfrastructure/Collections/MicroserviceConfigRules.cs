using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace MongoInfrastructure.Collections;

internal class MicroserviceConfigRules
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; }
}
