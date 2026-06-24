using MediatR;
using OrderManagement.Application.Products.Common;
using System;

namespace OrderManagement.Application.Products.Queries.GetProductById;

public record GetProductByIdQuery(Guid Id) : IRequest<ProductDto>;
