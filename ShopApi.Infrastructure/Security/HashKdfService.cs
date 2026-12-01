using System;
using ShopApi.Application.Interfaces;

namespace ShopApi.Infrastructure.Security;

public class HashKdfService:IKdfService
{
private readonly IHashService _hashService;

    public HashKdfService(IHashService hashService)
    {
        _hashService = hashService;
    }
    public string GetDerivedKey(string password, string? salt)
    {
        string result = string.IsNullOrEmpty(salt) ? password : salt + password;
        return _hashService.Hash(result);
    }

    public bool Verify(string hash, string password, string? salt)
    {
        var hash2 = GetDerivedKey(password, salt);
        return hash == hash2;
    }
}
