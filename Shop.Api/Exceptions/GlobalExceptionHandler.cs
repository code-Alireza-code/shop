using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Shop.Api.Exceptions;

public sealed class GlobalExceptionHandler(
  ILogger<GlobalExceptionHandler> logger,
  IProblemDetailsService problemDetailsService
) : IExceptionHandler
{
  public async ValueTask<bool> TryHandleAsync(
    HttpContext httpContext,
    Exception exception,
    CancellationToken cancellationToken
  )
  {
    logger.LogError(exception, "An unhandled exception occurred while processing the request.");

    var problemDetails = new ProblemDetails
    {
      Status = StatusCodes.Status500InternalServerError,
      Title = "Internal Server Error",
      Detail = "An unexpected error occurred while processing your request.",
      Instance = httpContext.Request.Path,
    };

    return await problemDetailsService.TryWriteAsync(
      new ProblemDetailsContext { HttpContext = httpContext, ProblemDetails = problemDetails }
    );
  }
}
