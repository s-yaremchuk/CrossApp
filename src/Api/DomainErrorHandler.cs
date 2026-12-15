using Core.Domain;
using Microsoft.AspNetCore.Diagnostics;

namespace Api;

public sealed class DomainErrorHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        int status = exception switch
        {
            BadHttpRequestException => 400,
            DomainException => 409,
            InvalidOperationException => 409,
            ArgumentException => 400,
            KeyNotFoundException => 404,
            _ => 500
        };
        context.Response.StatusCode = status;
        await Results.Problem(statusCode: status, title: status == 500 ? "Внутрішня помилка сервера" : exception.Message)
            .ExecuteAsync(context);
        return true;
    }
}
