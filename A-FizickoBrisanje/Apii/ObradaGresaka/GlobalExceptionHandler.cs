using Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using FluentValidation;

namespace Api.ObradaGresaka
{
        public class GlobalExceptionHandler : IExceptionHandler
        {
            private readonly ILogger<GlobalExceptionHandler> logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
            {
                this.logger = logger;
            }

            public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
            {
                IResult? rezultat = exception switch
                {
                    ValidationException v => Results.ValidationProblem(
                        v.Errors
                            .GroupBy(e => e.PropertyName)
                            .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray())),

                    NijePronadjenoException e => Results.Problem(title: "Nije pronađeno", detail: e.Message, statusCode: StatusCodes.Status404NotFound),
                    KonfliktException e => Results.Problem(title: "Konflikt", detail: e.Message, statusCode: StatusCodes.Status409Conflict),
                    PoslovnoPraviloException e => Results.Problem(title: "Poslovno pravilo", detail: e.Message, statusCode: StatusCodes.Status400BadRequest),
                    AuthException e => Results.Problem(title: "Neuspešna prijava", detail: e.Message, statusCode: StatusCodes.Status401Unauthorized),

                    _ => null // sve ostalo → 500
                };

                if (rezultat is null)
                {
                    logger.LogError(exception, "Neobrađena greška");
                    return false;
                }

                await rezultat.ExecuteAsync(httpContext);
                return true;
            }
        }
    }

