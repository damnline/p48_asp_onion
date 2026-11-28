namespace ShopApi.Domain.Exceptions;

public class NotFoundException(string message) : Exception(message);
