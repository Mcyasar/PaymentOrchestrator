using FluentValidation;

namespace PaymentOrchestrator.Features.AuthorizePayment;

public class AuthorizePaymentCommandValidator : AbstractValidator<AuthorizePaymentCommand>
{
    public AuthorizePaymentCommandValidator()
    {
        // Signature stub - validation rules implemented during Green Phase
    }
}
