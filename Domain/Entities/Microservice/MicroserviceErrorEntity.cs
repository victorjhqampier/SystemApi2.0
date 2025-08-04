
namespace Domain.Entities.Microservice;

public class MicroserviceErrorEntity
{
    public string? Identity { get; set; }
    public int? ChannelId { get; set; }
    public string? RequestHeaders { get; set; }
    public string RequestEndpoint { get; set; }
    public string? RequestPayload { get; set; }
    public int ErrorCode { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
    public string? ErrorStackTrace { get; set; }
    public string? ExceptionType { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow.AddHours(-5);
}
