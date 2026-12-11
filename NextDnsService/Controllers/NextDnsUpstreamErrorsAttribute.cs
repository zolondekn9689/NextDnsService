using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace NextDnsService.Controllers;

internal sealed class NextDnsUpstreamErrorsAttribute : ExceptionFilterAttribute
{
    public override void OnException(ExceptionContext context)
    {
        var status = context.Exception switch
        {
            HttpRequestException { StatusCode: { } code } when (int)code is 400 or 404 or 409 or 413 or 422 or 429 => (int)code,
            HttpRequestException or JsonException or InvalidDataException => StatusCodes.Status502BadGateway,
            OperationCanceledException when !context.HttpContext.RequestAborted.IsCancellationRequested
                => StatusCodes.Status504GatewayTimeout,
            _ => 0
        };

        if (status == 0)
            return;

        context.Result = new ObjectResult(new ProblemDetails
        {
            Status = status,
            Title = "The NextDNS request failed."
        }) { StatusCode = status };
        context.ExceptionHandled = true;
    }
}
