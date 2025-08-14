using System.Globalization;
using System.Net;
using Serilog;

namespace FocusBot.Common;

public class GlobalExceptionMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            Log.Error(ex, $"Error Message: {ex.Message}");
        
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
        
            await context.Response.WriteAsync(ex.Message);
        }
    }
}