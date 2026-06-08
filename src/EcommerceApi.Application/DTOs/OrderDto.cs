namespace EcommerceApi.Application.DTOs;

public record CreateOrderItemRequest(Guid ProductId, int Quantity);

public record CreateOrderRequest(IEnumerable<CreateOrderItemRequest> Items);

public record OrderItemResponse(
    Guid ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal Subtotal
);

public record OrderResponse(
    Guid Id,
    string Status,
    decimal Total,
    IEnumerable<OrderItemResponse> Items,
    DateTime CreatedAt
);