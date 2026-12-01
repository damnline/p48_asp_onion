using System;
using Microsoft.EntityFrameworkCore;
using ShopApi.Application.Interfaces;
using ShopApi.Domain.Entities;

namespace ShopApi.Infrastructure.Persistence;

public class DataContext : DbContext, IAppDbContext
{
    public DbSet<User> Users => Set<User>();

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Product> Products => Set<Product>();


    public DataContext(DbContextOptions options) :base(options){}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
    }
}
