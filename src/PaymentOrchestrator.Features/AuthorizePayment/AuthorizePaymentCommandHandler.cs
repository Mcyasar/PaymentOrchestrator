using PaymentOrchestrator.Domain.Common;

namespace PaymentOrchestrator.Features.AuthorizePayment;

public class AuthorizePaymentCommandHandler
{
    public Task<Result<AuthorizePaymentResponse>> HandleAsync(AuthorizePaymentCommand command, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
