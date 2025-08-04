
namespace Domain.Entities.Microservice;

public class MicroserviceConfigEntity
{
    public string Identity { get; set; }
    public int IdChannel { get; set; }
    public bool IsEnabled { get; set; } = true;
    public IEnumerable<string> IdConfigRules { get; set; }
    public bool IsDeprecated { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; } = DateTime.UtcNow;
}
