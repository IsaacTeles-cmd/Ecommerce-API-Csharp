namespace EcommerceApi.Domain.Exceptions;

public class InsufficientStockException : DomainException
{
    public InsufficientStockException(string productName, int available, int requested)
        : base($"Estoque insuficiente para '{productName}'. Disponível: {available}, Solicitado: {requested}") { }
}