using System;

namespace ShopApi.Application.Interfaces;

public interface IHashService
{
    string Hash(string data);
}
