using FluentAssertions;
using PaymentOrchestrator.Features.AuthorizePayment;
using Xunit;

namespace PaymentOrchestrator.UnitTests.Features.AuthorizePayment;

public class AuthorizePaymentCommandHandlerTests
{
    [Fact]
    public async Task HandleAsync_WithValidCommand_ShouldReturnSuccessfulResult()
    {
        // Given
        var handler = new AuthorizePaymentCommandHandler();
        var command = new AuthorizePaymentCommand(200.00m, "USD", "cust_001", "tok_visa");

        // When
        var result = await handler.HandleAsync(command);

        // Then
        result.IsSuccess.Should().BeTrue();
        result.Value.PaymentId.Should().NotBeEmpty();
        result.Value.TransactionId.Should().NotBeNullOrEmpty();
        result.Value.Status.Should().Be("Authorized");
    }

    [Fact]
    public async Task HandleAsync_WhenGatewayDeclines_ShouldReturnFailureResult()
    {
        // Given
        var handler = new AuthorizePaymentCommandHandler();
        var command = new AuthorizePaymentCommand(200.00m, "USD", "cust_001", "tok_declined");

        // When
        var result = await handler.HandleAsync(command);

        // Then
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Payment.Declined");
    }
}
