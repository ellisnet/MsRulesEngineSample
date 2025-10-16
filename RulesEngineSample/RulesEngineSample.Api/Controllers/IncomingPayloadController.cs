using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using RulesEngineSample.Evaluation;
using RulesEngineSample.Models;
using RulesEngineSample.Outbound;
using System;
using System.Threading.Tasks;

namespace RulesEngineSample.Api.Controllers;

public record ProcessingResult(bool IsProcessed, int? ResultId, string Message);

[ApiController]
public class IncomingPayloadController
{
    private readonly ILogger<IncomingPayloadController> _logger;

    public IncomingPayloadController(ILogger<IncomingPayloadController> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    [HttpPost("api/incoming/payload")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ProcessIncoming(IncomingPayload payload)
    {
        var result = new ProcessingResult(IsProcessed: false, ResultId: null, Message: "An unexpected problem occurred.");

        if (payload != null)
        {
            try
            {
                var evaluator = new IncomingPayloadEvaluator();
                var outboundBuilder = new ErpPayloadBuilder();

                var evalResult = await evaluator.Evaluate(payload);
                var resultPayload = outboundBuilder.BuildPayload(payload, evalResult);

                //Here we would do something with the result payload to make sure it gets to the intended ERP system

                result = new ProcessingResult(IsProcessed: true, ResultId: resultPayload.PayloadId, Message: "success");
            }
            catch (Exception e)
            {
                _logger.LogError(e, "An error occurred while processing an incoming payload.");
            }
        }

        return (result.IsProcessed)
            ? new OkObjectResult(result)
            : new BadRequestObjectResult(result);
    }
}
