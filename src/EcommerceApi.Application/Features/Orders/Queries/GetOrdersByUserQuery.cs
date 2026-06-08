using EcommerceApi.Application.DTOs;
using EcommerceApi.Domain.Interfaces;
using MediatR;

namespace EcommerceApi.Application.Features.Orders.Queries;

public record GetOrdersByUserQuery(Guid UserId) : IRequest<IEnumerable<OrderResponse>>;

public class GetOrdersByUserQueryHandler : IRequestHandler<GetOrdersByUserQuery, IEnumerable<OrderResponse>>
{
    private readonly IOrderRepository _orderRepository;

    public GetOrdersByUserQueryHandler(IOrderRepository orderRepository)
        => _orderRepository = orderRepository;

    public async Task<IEnumerable<OrderResponse>> Handle(GetOrdersByUserQuery request, CancellationToken cancellationToken)
    {
        var orders = await _orderRepository.GetByUserIdAsync(request.UserId);

        return orders.Select(o => new OrderResponse(
            o.Id,
            o.Status,
            o.Total,
            o.Items.Select(i => new OrderItemResponse(
                i.ProductId,
                i.Product?.Name ?? string.Empty,
                i.Quantity,
                i.UnitPrice,
                i.UnitPrice * i.Quantity)),
            o.CreatedAt));
    }
}