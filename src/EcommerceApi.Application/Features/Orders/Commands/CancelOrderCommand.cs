using EcommerceApi.Domain.Exceptions;
using EcommerceApi.Domain.Interfaces;
using MediatR;

namespace EcommerceApi.Application.Features.Orders.Commands;

public record CancelOrderCommand(Guid OrderId, Guid UserId) : IRequest;

public class CancelOrderCommandHandler : IRequestHandler<CancelOrderCommand>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;

    public CancelOrderCommandHandler(
        IOrderRepository orderRepository,
        IProductRepository productRepository)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
    }

    public async Task Handle(CancelOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetWithItemsAsync(request.OrderId)
            ?? throw new DomainException("Pedido não encontrado.");

        if (order.UserId != request.UserId)
            throw new DomainException("Acesso negado.");

        if (order.Status == "Cancelled")
            throw new DomainException("Pedido já está cancelado.");

        if (order.Status != "Pending")
            throw new DomainException("Apenas pedidos pendentes podem ser cancelados.");

        // devolve estoque
        foreach (var item in order.Items)
        {
            var product = await _productRepository.GetByIdAsync(item.ProductId);
            if (product is not null)
            {
                product.Stock += item.Quantity;
                await _productRepository.UpdateAsync(product);
            }
        }

        order.Status = "Cancelled";
        await _orderRepository.UpdateAsync(order);
    }
}