using System.Text.Json;
using api_dotnet.Domain.Exceptions;

namespace api_dotnet.Api.Middlewares;

public class ErrorHandleMiddleware
{
    private readonly RequestDelegate _next;

    public ErrorHandleMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (CustomApiException ex)
        {
            context.Response.StatusCode = ex.StatusCode;
            context.Response.ContentType = "application/json";

            var response = new { error = ex.Error, message = ex.Message };
            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Unexpected error: {ex}");

            context.Response.StatusCode = 500;
            context.Response.ContentType = "application/json";

            var response = new { error = "Internal Server Error", message = "Internal Server Error" };
            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}
