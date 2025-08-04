using System.Text.Json.Serialization;

namespace Application.Adapters.Internals;

public class FieldErrorInternalAdapter
{
    public string Status_code { set; get; }
    public string Message { set; get; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Field { set; get; }
}
