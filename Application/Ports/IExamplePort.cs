
using Application.Adapters.Example;
using Application.Adapters.Requests;

namespace Application.Ports;

public interface IExamplePort
{
    public Task<RetrieveExampleAdapter> ShowExampleAsync(HeaderRequestAdapter header, RequestSettingUserAdapter body);    
}
