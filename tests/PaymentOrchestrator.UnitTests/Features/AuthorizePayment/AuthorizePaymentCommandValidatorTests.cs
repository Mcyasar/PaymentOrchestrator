using FluentAssertions;
using FluentValidation.TestHelper;
using PaymentOrchestrator.Features.AuthorizePayment;
using Xunit;

namespace PaymentOrchestrator.UnitTests.Features.AuthorizePayment;

public class AuthorizePaymentCommandValidatorTests
{
    private readonly AuthorizePaymentCommandValidator _validator = new();

    [Fact]
    public void Validate_WithValidCommand_ShouldNotHaveAnyValidationErrors()
    {
        // Given
        var command = new AuthorizePaymentCommand(200.00m, "USD", "cust_001", "tok_visa");

        // When
        var result = _validator.TestValidate(command);

        // Then
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WithNegativeAmount_ShouldHaveValidationErrorForAmount()
    {
        // Given
        var command = new AuthorizePaymentCommand(-50.00m, "USD", "cust_001", "tok_visa");

        // When
        var result = _validator.TestValidate(command);

        // Then
        result.ShouldHaveValidationErrorFor(x => x.Amount);
    }

    [Fact]
    public void Validate_WithEmptyCurrency_ShouldHaveValidationErrorForCurrency()
    {
        // Given
        var command = new AuthorizePaymentCommand(200.00m, "", "cust_001", "tok_visa");

        // When
        var result = _validator.TestValidate(command);

        // Then
        result.ShouldHaveValidationErrorFor(x => x.Currency);
    }

    [Fact]
    public void Validate_WithEmptyCustomerId_ShouldHaveValidationErrorForCustomerId()
    {
        // Given
        var command = new AuthorizePaymentCommand(200.00m, "USD", "", "tok_visa");

        // When
        var result = _validator.TestValidate(command);

        // Then
        result.ShouldHaveValidationErrorFor(x => x.CustomerId);
    }

    [Fact]
    public void Validate_WithEmptyPaymentMethodToken_ShouldHaveValidationErrorForPaymentMethodToken()
    {
        // Given
        var command = new AuthorizePaymentCommand(200.00m, "USD", "cust_001", "");

        // When
        var result = _validator.TestValidate(command);

        // Then
        result.ShouldHaveValidationErrorFor(x => x.PaymentMethodToken);
    }
}
