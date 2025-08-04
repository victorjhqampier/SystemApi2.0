using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using System.ComponentModel.DataAnnotations;

namespace MongoInfrastructure.Collections;

internal class MicroserviceErrors
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; }

    [Required]
    [BsonElement("indexKey")]
    public string IndexKey { get; set; }

    [BsonElement("channelId")]
    public int? ChannelId { get; set; }

    [BsonElement("requestHeaders")]
    public string? RequestHeaders { get; set; }

    [Required]
    [BsonElement("requestEndpoint")]
    public string RequestEndpoint { get; set; }

    [BsonElement("requestPayload")]
    public string? RequestPayload { get; set; }

    [Required]
    [BsonElement("errorCode")]
    public string ErrorCode { get; set; }

    [Required]
    [BsonElement("errorMessage")]
    public string ErrorMessage { get; set; } = string.Empty;

    [BsonElement("errorStackTrace")]
    public string? ErrorStackTrace { get; set; }

    [BsonElement("errorExceptionType")]
    public string? ErrorExceptionType { get; set; }

    [Required]
    [BsonElement("status")]
    public bool Status { get; set; } = false;

    [Required]
    [BsonElement("timestamp")]
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
