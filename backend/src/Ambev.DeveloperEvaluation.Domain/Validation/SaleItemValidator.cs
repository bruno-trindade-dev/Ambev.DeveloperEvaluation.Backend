using Ambev.DeveloperEvaluation.Domain.Entities;
using FluentValidation;

namespace Ambev.DeveloperEvaluation.Domain.Validation;

public class SaleItemValidator : AbstractValidator<SaleItem>
{
    public SaleItemValidator()
    {
        RuleFor(item => item.Product)
            .NotEmpty()
            .WithMessage("Product name must not be empty.")
            .MaximumLength(100)
            .WithMessage("Product name must not exceed 100 characters.");

        RuleFor(item => item.Quantity)
            .GreaterThan(0)
            .WithMessage("Quantity must be greater than zero.")
            .LessThanOrEqualTo(20)
            .WithMessage("You cannot sell more than 20 identical items.");

        RuleFor(item => item.UnitPrice)
            .GreaterThan(0)
            .WithMessage("Unit price must be greater than zero.");

        RuleFor(item => item.DiscountRate)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Discount rate cannot be negative.")
            .LessThanOrEqualTo(1)
            .WithMessage("Discount rate must be a fraction (e.g., 0.2 for 20%).");

        RuleFor(item => item.Total)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Total must be greater than or equal to zero.");
    }
}
