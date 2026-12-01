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
    IRandomService _randomSerivce;
    IKdfService _kdfService;
    IJwtProvider _jwtProvider;
    public RegisterHandler(IAppDbContext db, IJwtProvider jwtProvider, IKdfService kdfService, IRandomService randomSerivce)
    {
        _db = db;
        _jwtProvider = jwtProvider;
        _kdfService = kdfService;
        _randomSerivce = randomSerivce;
    }

    public async Task<string> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim();
        if(await _db.Users.AnyAsync(u=>u.Email == request.Email)) throw new DomainException("Email already in use");

        var role = request.IsAdmin? UserRole.Admin : UserRole.User;
        
        var passwordSalt = _randomSerivce.RandomString(6);
        var user = new User(email,passwordSalt, _kdfService.GetDerivedKey(request.Password, passwordSalt),role);
        _db.Users.Add(user);
        await _db.SaveChangesAsync(cancellationToken);

        return _jwtProvider.GenerateToken(user);
    }
}
