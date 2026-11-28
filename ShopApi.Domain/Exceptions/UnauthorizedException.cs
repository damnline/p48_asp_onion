namespace ShopApi.Domain.Exceptions;

public class UnauthorizedException(string message) : Exception(message);
