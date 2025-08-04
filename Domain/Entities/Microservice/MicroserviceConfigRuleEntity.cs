namespace Domain.Entities.Microservice;

public class MicroserviceConfigRuleEntity
{
    public string Identity { get; set; }
    public int RequestLimit { get; set; }
    public decimal ComissionPercentage { get; set; }
    public bool IsDeprecated { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
