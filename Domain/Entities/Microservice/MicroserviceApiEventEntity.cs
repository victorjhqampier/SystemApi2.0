namespace Domain.Entities.Microservice;

public class MicroserviceApiEventEntity
{
    public string? Identity { get; set; } // _id (ObjectId como string)
    public string? MainIdentity { get; set; } // _mainId (ObjectId como string)
    public string TraceId { get; set; } = "";    // UUID generado por backend
    public string Keyword { get; set; } = "";  // usuario/dni/dispositivo
    public int MicroserviceId { get; set; }
    public int ChannelId { get; set; }
    public string? RequestUri { get; set; }
    public string? RequestHeader { get; set; }
    public string? RequestPayload { get; set; }
    public DateTime RequestDatetime { get; set; }
    public int ResponseCode { get; set; } = 0;
    public string? ResponsePayload { get; set; }
    public DateTime ResponseDatetime { get; set; } = DateTime.UtcNow.AddHours(-5);
}
