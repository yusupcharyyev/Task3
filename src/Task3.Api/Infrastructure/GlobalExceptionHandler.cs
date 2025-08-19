using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using Task3.Services.Logging;

namespace Task3.Infrastructure
{
    public sealed class GlobalExceptionHandler(IAppFileLogger fileLogger, IProblemDetailsService problemDetailsService) : IExceptionHandler
    {
        private readonly IAppFileLogger _fileLogger = fileLogger;
        private readonly IProblemDetailsService _problemDetailsService = problemDetailsService;

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            _fileLogger.LogError(string.Format("Yakalanamayan bir hata oluştu: {0}", exception.Message), exception);

            httpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var problemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Beklenmeyen bir hata oluştu.",
                Detail = exception.Message,
            };

            return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = problemDetails,
                Exception = exception
            });
        }
    }
}
