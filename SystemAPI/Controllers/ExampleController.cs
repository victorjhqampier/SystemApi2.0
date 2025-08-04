using Application.Adapters.Requests;
using Application.Helpers;
using Application.Ports;
using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;

namespace SystemAPI.Controllers;

[Route("system-api-s/v1/example")]
[ApiController]
public class ExampleController : ControllerBase
{
    private readonly IExamplePort _exampleUsecase;
    private readonly IErrorPort _errorPort;
    private readonly ILogger<ExampleController> _logger;

    public ExampleController(ILogger<ExampleController> logger, IExamplePort exampleUsecase, IErrorPort errorPort)
    {
        _logger = logger;
        _exampleUsecase = exampleUsecase;
        _errorPort = errorPort;
    }

    //[Authorize(Policy = "ReadScope")] // validate by JWT claim
    //[ArixAuthorize("WriteSetProf")] //Validate Scope by axscope HEADER
    [HttpPost]
    public async Task<IActionResult> Get([FromHeader] string userIdentity, [FromBody] RequestSettingUserAdapter body)
    {
        string API_ENDPOINT = "v1/example";
        var header = new HeaderRequestAdapter { userIdentity = userIdentity };
        try
        {
            var useCase = await _exampleUsecase.ShowExampleAsync(header, body);
            if (useCase.statusCode == 204)
            {
                _logger.LogWarning($"[{useCase.statusCode}] {API_ENDPOINT}");
                return NoContent();
            }

            return StatusCode(useCase.statusCode, useCase);
        }
        catch (Exception ex)
        {
            var tracer = Regex.Replace(ex.StackTrace ?? "", @"\sat\s(.*?)\sin\s", string.Empty).Trim();
            _logger.LogError($"[500] {API_ENDPOINT} \n>{ex.Message} \n>{tracer}");
            await _errorPort.SaveErrorAsync(header.userIdentity,
                new Domain.Entities.Microservice.MicroserviceErrorEntity
                {
                    ChannelId = 11,
                    RequestHeaders = SerializationHelper.ObjectToBase64(header),
                    RequestEndpoint = API_ENDPOINT,
                    RequestPayload = SerializationHelper.ObjectToBase64(body),
                    ErrorCode = 10098,
                    ErrorMessage = ex.Message,
                    ErrorStackTrace = tracer ?? string.Empty,
                    ExceptionType = ex.GetType().ToString(),
                    Timestamp = DateTime.UtcNow.AddHours(-5)
                }
            );

            return StatusCode(500, EasyResponseHelper.EasyInternalErrorRespond(10098));
        }
    }

}
