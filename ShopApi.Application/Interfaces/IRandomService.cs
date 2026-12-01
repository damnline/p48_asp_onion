using System;

namespace ShopApi.Application.Interfaces;

public interface IRandomService
{
    string RandomString(int length);
    string ConfirmCode(int length);
    string RandomNumberUseDate();
}
