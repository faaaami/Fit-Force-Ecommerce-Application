using System.Net;
using System.Text.Json;
using SupplementStore.Application.Common.Exceptions;
using SupplementStore.Application.Common.Responses;

namespace SupplementStore.API.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public GlobalExceptionMiddleware(
        RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(
                context,
                ex);
        }
    }

    private static async Task HandleExceptionAsync(
        HttpContext context,
        Exception exception)
    {
        var response = new ApiResponse<object>();

        switch (exception)
        {
            case BadRequestException:
                context.Response.StatusCode =
                    (int)HttpStatusCode.BadRequest;

                response.Success = false;
                response.Message = exception.Message;
                break;

            case UnauthorizedException:
                context.Response.StatusCode =
                    (int)HttpStatusCode.Unauthorized;

                response.Success = false;
                response.Message = exception.Message;
                break;

            case NotFoundException:
                context.Response.StatusCode =
                    (int)HttpStatusCode.NotFound;

                response.Success = false;
                response.Message = exception.Message;
                break;

            default:
                context.Response.StatusCode =
                    (int)HttpStatusCode.InternalServerError;

                response.Success = false;
                response.Message = exception.Message;
                break;
        }

        context.Response.ContentType =
            "application/json";

        var json = JsonSerializer.Serialize(response);

        await context.Response.WriteAsync(json);
    }
}