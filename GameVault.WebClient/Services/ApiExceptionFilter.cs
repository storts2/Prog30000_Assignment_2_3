using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Net;
using System.Text.Json;

namespace GameVault.WebClient.Services;

// Centralized handling for every protected API call, including expired tokens.
public sealed class ApiExceptionFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context) { }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        if (context.Exception == null || context.ExceptionHandled || context.Controller is not Controller controller) return;
        if (context.Exception is GameVaultApiException api)
        {
            switch (api.StatusCode)
            {
                case HttpStatusCode.Unauthorized:
                    controller.HttpContext.Session.Clear();
                    controller.TempData["Error"] = "401 Unauthorized: Please log in again.";
                    context.Result = controller.RedirectToAction("Login", "Auth");
                    break;
                case HttpStatusCode.Forbidden:
                    controller.TempData["Error"] = "403 Forbidden: Your account does not have permission for this operation.";
                    context.Result = controller.RedirectToAction("Index", "Home");
                    break;
                case HttpStatusCode.NotFound:
                    controller.TempData["Error"] = "404 Not Found: The requested record no longer exists.";
                    context.Result = controller.RedirectToAction("Index", "Home");
                    break;
                case HttpStatusCode.BadRequest:
                    controller.TempData["Error"] = "400 Bad Request: Check the submitted values and try again.";
                    context.Result = controller.RedirectToAction("Index", "Home");
                    break;
                default:
                    controller.TempData["Error"] = $"The API returned HTTP {(int)api.StatusCode}. Please try again.";
                    context.Result = controller.RedirectToAction("Index", "Home");
                    break;
            }
        }
        else if (context.Exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            controller.TempData["Error"] = "The GameVault API is unavailable or returned an invalid response. Check that both projects are running.";
            context.Result = controller.RedirectToAction("Index", "Home");
        }
        else return;
        context.ExceptionHandled = true;
    }
}
