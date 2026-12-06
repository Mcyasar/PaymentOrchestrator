using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace PaymentOrchestrator.Features.AuthorizePayment;

public static class AuthorizePaymentEndpoint
{
    public static void MapAuthorizePaymentEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/payments/authorize", async (
            AuthorizePaymentCommand command,
            AuthorizePaymentCommandHandler handler,
            AuthorizePaymentCommandValidator validator,
            CancellationToken cancellationToken) =>
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            if (!validationResult.IsValid)
            {
                return Results.ValidationProblem(validationResult.ToDictionary());
            }

            var result = await handler.HandleAsync(command, cancellationToken);
            if (result.IsFailure)
            {
                if (result.Error.Code == "Payment.Declined")
                {
                    return Results.UnprocessableEntity(result.Error);
                }

                return Results.BadRequest(result.Error);
            }

            return Results.Ok(result.Value);
        });
    }
}
