using System;

namespace ShopApi.Application.Interfaces;

public interface IPasswordHasher
{
    string Hash(string password, string? passwordSalt);
    bool Verify(string password, string hash, string? passwordSalt);
}
