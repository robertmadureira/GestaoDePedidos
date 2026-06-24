using MediatR;
using Microsoft.EntityFrameworkCore;
using OrderManagement.Application.Common;
using OrderManagement.Application.Customers.Common;
using OrderManagement.Domain.Repositories;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace OrderManagement.Application.Customers.Queries.ListCustomers;

public class ListCustomersHandler : IRequestHandler<ListCustomersQuery, PagedResult<CustomerDto>>
{
    private readonly ICustomerRepository _customerRepository;

    public ListCustomersHandler(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task<PagedResult<CustomerDto>> Handle(ListCustomersQuery request, CancellationToken cancellationToken)
    {
        var query = _customerRepository.GetQueryable();

        var cursorData = CursorSerializer.Deserialize(request.Cursor);
        if (cursorData != null)
        {
            var cursorDate = cursorData.Value.CreatedAt;
            var cursorId = cursorData.Value.Id;
            query = query.Where(c => c.CreatedAt < cursorDate || (c.CreatedAt == cursorDate && c.Id < cursorId));
        }

        query = query
            .OrderByDescending(c => c.CreatedAt)
            .ThenByDescending(c => c.Id)
            .Take(request.Limit + 1);

        var customers = await query.ToListAsync(cancellationToken);

        var hasNextPage = customers.Count > request.Limit;
        if (hasNextPage)
        {
            customers.RemoveAt(customers.Count - 1);
        }

        var dtos = customers.Select(c => new CustomerDto(
            c.Id,
            c.Name,
            c.Email,
            c.Address?.Street,
            c.Address?.City,
            c.Address?.ZipCode,
            c.CreatedAt
        )).ToList();

        string? nextCursor = null;
        if (hasNextPage && customers.Count > 0)
        {
            var lastCustomer = customers[^1];
            nextCursor = CursorSerializer.Serialize(lastCustomer.CreatedAt, lastCustomer.Id);
        }

        return new PagedResult<CustomerDto>(dtos, nextCursor, hasNextPage);
    }
}
