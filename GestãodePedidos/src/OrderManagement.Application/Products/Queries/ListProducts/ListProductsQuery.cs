using MediatR;
using OrderManagement.Application.Common;
using OrderManagement.Application.Products.Common;

namespace OrderManagement.Application.Products.Queries.ListProducts;

public record ListProductsQuery(
    string? Cursor,
    int Limit = 20
) : IRequest<PagedResult<ProductDto>>;
