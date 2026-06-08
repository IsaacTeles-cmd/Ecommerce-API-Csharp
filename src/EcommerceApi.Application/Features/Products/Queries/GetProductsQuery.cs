using EcommerceApi.Application.DTOs;
using EcommerceApi.Domain.Interfaces;
using MediatR;

namespace EcommerceApi.Application.Features.Products.Queries;

public record GetProductsQuery(
    int Page,
    int PageSize,
    string? Search,
    Guid? CategoryId) : IRequest<PagedResponse<ProductResponse>>;

public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, PagedResponse<ProductResponse>>
{
    private readonly IProductRepository _productRepository;

    public GetProductsQueryHandler(IProductRepository productRepository)
        => _productRepository = productRepository;

    public async Task<PagedResponse<ProductResponse>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var (items, total) = await _productRepository.GetPagedAsync(
            request.Page, request.PageSize, request.Search, request.CategoryId);

        var responses = items.Select(p => new ProductResponse(
            p.Id, p.Name, p.Description, p.Price, p.Stock,
            p.Category?.Name ?? string.Empty, p.CreatedAt));

        var totalPages = (int)Math.Ceiling(total / (double)request.PageSize);

        return new PagedResponse<ProductResponse>(
            responses, request.Page, request.PageSize, total, totalPages,
            request.Page < totalPages, request.Page > 1);
    }
}