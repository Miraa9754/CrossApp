using Core;
using Microsoft.AspNetCore.Diagnostics;

namespace Api;

public sealed class DomainExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not DomainException)
            return false;

        await Results.Problem(
            statusCode: StatusCodes.Status400BadRequest,
            title: "Помилка бізнес-правила",
            detail: exception.Message
        ).ExecuteAsync(httpContext);

        return true;
    }
}
