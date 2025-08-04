using System.Text.Json.Serialization;

namespace Application.Adapters.Internals;

public class ResponseInternalAdapter
{    
    [JsonIgnore]
    public int StatusCode { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<FieldErrorInternalAdapter>? Errors { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public dynamic? Response { set; get; }
}
