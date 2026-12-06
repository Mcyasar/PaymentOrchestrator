using PaymentOrchestrator.Domain.Common;

namespace PaymentOrchestrator.Features.AuthorizePayment;

public class AuthorizePaymentCommandHandler
{
    public Task<Result<AuthorizePaymentResponse>> HandleAsync(AuthorizePaymentCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (command.PaymentMethodToken == "tok_declined")
        {
            return Task.FromResult(Result.Failure<AuthorizePaymentResponse>(
                new Error("Payment.Declined", "The payment authorization request was declined by the gateway.")));
        }

        var paymentId = Guid.NewGuid();
        var transactionId = "tx_" + Guid.NewGuid().ToString("N")[..8];
        var response = new AuthorizePaymentResponse(paymentId, transactionId, "Authorized");

        return Task.FromResult(Result.Success(response));
    }
}

