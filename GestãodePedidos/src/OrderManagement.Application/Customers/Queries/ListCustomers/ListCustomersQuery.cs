using MediatR;
using OrderManagement.Application.Common;
using OrderManagement.Application.Customers.Common;

namespace OrderManagement.Application.Customers.Queries.ListCustomers;

public record ListCustomersQuery(
    string? Cursor,
    int Limit = 20
) : IRequest<PagedResult<CustomerDto>>;
