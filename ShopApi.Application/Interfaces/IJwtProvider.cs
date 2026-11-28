using System;
using ShopApi.Domain.Entities;

namespace ShopApi.Application.Interfaces;

public interface IJwtProvider
{
    string GenerateToken(User user);
}
