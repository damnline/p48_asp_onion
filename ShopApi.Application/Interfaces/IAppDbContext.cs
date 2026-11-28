using System;
using Microsoft.EntityFrameworkCore;
using ShopApi.Domain.Entities;

namespace ShopApi.Application.Interfaces;

public interface IAppDbContext
{
    DbSet<User> Users{get;}
    DbSet<Category> Categories{get;}
    DbSet<Product> Products{get;}
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
