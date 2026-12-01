using System;

namespace ShopApi.Application.Interfaces;

public interface IKdfService
{
    string GetDerivedKey(string password, string? salt);
    bool Verify(string hash, string password, string? salt);
}
