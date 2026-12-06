namespace PaymentOrchestrator.Features.AuthorizePayment;

public record AuthorizePaymentCommand(
    decimal Amount,
    string Currency,
    string CustomerId,
    string PaymentMethodToken);
