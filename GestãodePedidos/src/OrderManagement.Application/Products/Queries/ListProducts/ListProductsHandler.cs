using MediatR;
using Microsoft.EntityFrameworkCore;
using OrderManagement.Application.Common;
using OrderManagement.Application.Products.Common;
using OrderManagement.Domain.Repositories;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace OrderManagement.Application.Products.Queries.ListProducts;

public class ListProductsHandler : IRequestHandler<ListProductsQuery, PagedResult<ProductDto>>
{
    private readonly IProductRepository _productRepository;

    public ListProductsHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<PagedResult<ProductDto>> Handle(ListProductsQuery request, CancellationToken cancellationToken)
    {
        var query = _productRepository.GetQueryable();

        var cursorData = CursorSerializer.Deserialize(request.Cursor);
        if (cursorData != null)
        {
            var cursorDate = cursorData.Value.CreatedAt;
            var cursorId = cursorData.Value.Id;
            query = query.Where(p => p.CreatedAt < cursorDate || (p.CreatedAt == cursorDate && p.Id < cursorId));
        }

        query = query
            .OrderByDescending(p => p.CreatedAt)
            .ThenByDescending(p => p.Id)
            .Take(request.Limit + 1);

        var products = await query.ToListAsync(cancellationToken);

        var hasNextPage = products.Count > request.Limit;
        if (hasNextPage)
        {
            products.RemoveAt(products.Count - 1);
        }

        var dtos = products.Select(p => new ProductDto(
            p.Id,
            p.Name,
            p.Description,
            p.Price.Amount,
            p.Price.Currency,
            p.StockQuantity,
            p.CreatedAt,
            p.UpdatedAt
        )).ToList();

        string? nextCursor = null;
        if (hasNextPage && products.Count > 0)
        {
            var lastProduct = products[^1];
            nextCursor = CursorSerializer.Serialize(lastProduct.CreatedAt, lastProduct.Id);
        }

        return new PagedResult<ProductDto>(dtos, nextCursor, hasNextPage);
    }
}
