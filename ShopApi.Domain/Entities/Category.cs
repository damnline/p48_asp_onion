using System;
using ShopApi.Domain.Exceptions;

namespace ShopApi.Domain.Entities;

public class Category
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; } = string.Empty;

    private readonly List<Product>? _products;
    public IReadOnlyCollection<Product>? Products => _products?.AsReadOnly();
    public Category() { }
    public Category(string name)
    {
        if (string.IsNullOrEmpty(name)) throw new DomainException("Category name is required");
        Name = name;
    }
}
