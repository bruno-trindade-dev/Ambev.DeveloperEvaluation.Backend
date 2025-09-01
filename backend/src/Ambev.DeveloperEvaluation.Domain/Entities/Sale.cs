using Ambev.DeveloperEvaluation.Common.Validation;
using Ambev.DeveloperEvaluation.Domain.Common;
using Ambev.DeveloperEvaluation.Domain.Validation;

namespace Ambev.DeveloperEvaluation.Domain.Entities;

/// <summary>
/// Represents a sales transaction in the system.
/// This entity follows domain-driven design principles and includes business rules validation.
/// </summary>
public class Sale : BaseEntity
{
    /// <summary>
    /// Gets or sets the unique number of the sale.
    /// </summary>
    public string SaleNumber { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the date when the sale was made.
    /// </summary>
    public DateTime Date { get; set; }

    /// <summary>
    /// Gets or sets the name or identifier of the customer.
    /// </summary>
    public string Customer { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the branch where the sale was made.
    /// </summary>
    public string Branch { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets whether the sale has been cancelled.
    /// </summary>
    public bool Cancelled { get; private set; }

    /// <summary>
    /// Gets the items associated with this sale.
    /// </summary>
    public ICollection<SaleItem> Items { get; set; } = [];

    /// <summary>
    /// Gets the total value of the sale (calculated from the items).
    /// </summary>
    public decimal Total => Items.Sum(i => i.Total);

    /// <summary>
    /// Initializes a new instance of the <see cref="Sale"/> class.
    /// </summary>
    public Sale()
    {
        Date = DateTime.UtcNow;
    }

    /// <summary>
    /// Adds an item to the sale, applying business rules for discounts.
    /// </summary>
    /// <param name="product">Product name or identifier</param>
    /// <param name="quantity">Quantity of the product</param>
    /// <param name="unitPrice">Unit price of the product</param>
    /// <exception cref="InvalidOperationException">Thrown when quantity exceeds 20 items</exception>
    public void AddItem(string product, int quantity, decimal unitPrice)
    {
        if (quantity > 20)
            throw new InvalidOperationException("Cannot sell more than 20 identical items.");

        decimal discountRate = 0m;
        if (quantity >= 10) discountRate = 0.20m;
        else if (quantity >= 4) discountRate = 0.10m;

        Items.Add(new SaleItem(product, quantity, unitPrice, discountRate));
    }

    /// <summary>
    /// Cancels the entire sale.
    /// </summary>
    public void Cancel()
    {
        Cancelled = true;
    }

    /// <summary>
    /// Performs validation of the sale entity using the SaleValidator rules.
    /// </summary>
    /// <returns>
    /// A <see cref="ValidationResultDetail"/> containing validation result and errors if any.
    /// </returns>
    public ValidationResultDetail Validate()
    {
        var validator = new SaleValidator();
        var result = validator.Validate(this);
        return new ValidationResultDetail
        {
            IsValid = result.IsValid,
            Errors = result.Errors.Select(o => (ValidationErrorDetail)o)
        };
    }
}
