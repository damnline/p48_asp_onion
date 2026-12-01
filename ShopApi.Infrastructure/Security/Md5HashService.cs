using System;
using ShopApi.Application.Interfaces;

namespace ShopApi.Infrastructure.Security;

public class Md5HashService : IHashService
{
    public string Hash(string data)
    {
        using var md5 = System.Security.Cryptography.MD5.Create();
        return Convert.ToHexString(md5.ComputeHash(System.Text.Encoding.UTF8.GetBytes(data)));
    }
}
