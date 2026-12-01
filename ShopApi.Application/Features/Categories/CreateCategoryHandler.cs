using System;
using MediatR;
using ShopApi.Application.Interfaces;
using ShopApi.Domain.Entities;

namespace ShopApi.Application.Features.Categories;

public record CreateCategoryCommand(string name):IRequest<Guid>;

public class CreateCategoryHandler : IRequestHandler<CreateCategoryCommand, Guid>
{
    private readonly IAppDbContext _db;
    public CreateCategoryHandler(IAppDbContext db)
    {
        _db = db;
    }
    public async Task<Guid> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = new Category(request.name);
        _db.Categories.Add(category);
        await _db.SaveChangesAsync();

        return category.Id;
    }
}
