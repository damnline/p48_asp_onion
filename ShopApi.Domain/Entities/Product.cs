using System;
using ShopApi.Domain.Exceptions;

namespace ShopApi.Domain.Entities;

public class Product
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid CategoryId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public decimal Price { get; private set; }

    public Category? Category { get; private set; }

    public Product() { }
    public Product(string title, decimal price, Guid categoryId)
    {
        if (string.IsNullOrEmpty(title)) throw new DomainException("Product title is required");
        if (price <= 0) throw new DomainException("Product price must be gt 0");
        if (categoryId == Guid.Empty) throw new DomainException("CategoryId is required");
        Title = title;
        Price = price;
        CategoryId = categoryId;
    }
}
