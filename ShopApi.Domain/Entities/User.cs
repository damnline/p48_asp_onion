using ShopApi.Domain.Enums;
using ShopApi.Domain.Exceptions;

namespace ShopApi.Domain.Entities;

public class User
{
    public Guid Id{get;private set;} = Guid.NewGuid();
    public string Email{get;private set;} = string.Empty;
    public string PasswordSalt{get; private set;} = string.Empty;
    public string PasswordHash{get; private set;} = string.Empty;
    public UserRole Role{get; private set;}
    public User(string email, string passwordSalt, string passwordHash, UserRole role = UserRole.User)
    {
        if (string.IsNullOrEmpty(email))
        {
            throw new DomainException("Email is required");
        }
        Email = email.Trim();
        PasswordHash = passwordHash;
        PasswordSalt = passwordSalt;
        Role = role;
    }
}
