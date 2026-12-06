namespace PaymentOrchestrator.Features.AuthorizePayment;

public record AuthorizePaymentResponse(
    Guid PaymentId,
    string TransactionId,
    string Status);
