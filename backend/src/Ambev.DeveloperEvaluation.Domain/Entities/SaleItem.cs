using Ambev.DeveloperEvaluation.Domain.Common;

namespace Ambev.DeveloperEvaluation.Domain.Entities;

/// <summary>
/// Represents an item of a sale, including product, quantity, pricing and discount.
/// </summary>
public class SaleItem : BaseEntity
{
    public Guid SaleId { get; set; }
    public Sale Sale { get; set; } = null!;

    public string Product { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal DiscountRate { get; set; }

    public decimal Total => (UnitPrice * Quantity) * (1 - DiscountRate);

    public SaleItem(string product, int quantity, decimal unitPrice, decimal discountRate)
    {
        Product = product;
        Quantity = quantity;
        UnitPrice = unitPrice;
        DiscountRate = discountRate;
    }

    // EF Core needs a parameterless constructor
    protected SaleItem() { }
}
