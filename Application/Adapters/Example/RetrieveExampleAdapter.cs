using System.Text.Json.Serialization;
using Application.Adapters.Internals;

namespace Application.Adapters.Example;

public class RetrieveExampleAdapter : BianResponseAdapter
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public RetrieveExampleResponse? RetrieveExampleResponse { set; get; }
}

public class RetrieveExampleResponse
{
    public string data { set; get; }
}