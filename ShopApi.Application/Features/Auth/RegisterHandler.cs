using System;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ShopApi.Application.Interfaces;
using ShopApi.Domain.Entities;
using ShopApi.Domain.Enums;
using ShopApi.Domain.Exceptions;

namespace ShopApi.Application.Features.Auth;

// TODO: Створити нормальний клас для об'єкту запита, додати валідацію
public record RegisterCommand(string Email, string Password, bool IsAdmin = false):IRequest<string>;

public class RegisterHandler: IRequestHandler<RegisterCommand, string>
{
    IAppDbContext _db;
    IPasswordHasher _hasher;
    IJwtProvider _jwtProvider;
    public RegisterHandler(IAppDbContext db, IPasswordHasher hasher, IJwtProvider jwtProvider)
    {
        _db = db;
        _hasher = hasher;
        _jwtProvider = jwtProvider;
    }

    public async Task<string> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim();
        if(await _db.Users.AnyAsync(u=>u.Email == request.Email)) throw new DomainException("Email already in use");

        var role = request.IsAdmin? UserRole.Admin : UserRole.User;

        var user = new User(email,"$@lt", _hasher.Hash(request.Password, "$@lt"),role);
        _db.Users.Add(user);
        await _db.SaveChangesAsync(cancellationToken);

        return _jwtProvider.GenerateToken(user);
    }
}
