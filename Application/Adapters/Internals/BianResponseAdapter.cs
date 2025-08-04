using System.Text.Json.Serialization;

namespace Application.Adapters.Internals;

public class BianResponseAdapter
{    
    [JsonIgnore]
    public int statusCode {  get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<BianErrorInternalAdapter>? errors { get; set; }
}
