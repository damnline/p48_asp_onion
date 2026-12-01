using MediatR;
using Microsoft.EntityFrameworkCore;
using ShopApi.Application.Interfaces;
using ShopApi.Domain.Entities;

namespace ShopApi.Application.Features.Categories;

public record CategoryDto(Guid Id, string name);
public record GetCategoriesQuery:IRequest<List<CategoryDto>>;

public class GetCategoriesHandler : IRequestHandler<GetCategoriesQuery, List<CategoryDto>>
{
    private readonly IAppDbContext _db;
    public GetCategoriesHandler(IAppDbContext db)
    {
        _db = db;
    }
    public async Task<List<CategoryDto>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
    {
        return await _db.Categories
            .AsNoTracking()
            .Select(c=>new CategoryDto(c.Id, c.Name))
            .ToListAsync();
    }
}