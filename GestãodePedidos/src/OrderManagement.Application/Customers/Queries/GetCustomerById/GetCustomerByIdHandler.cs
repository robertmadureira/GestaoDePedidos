using MediatR;
using OrderManagement.Application.Customers.Common;
using OrderManagement.Domain.Exceptions;
using OrderManagement.Domain.Repositories;
using System.Threading;
using System.Threading.Tasks;

namespace OrderManagement.Application.Customers.Queries.GetCustomerById;

public class GetCustomerByIdHandler : IRequestHandler<GetCustomerByIdQuery, CustomerDto>
{
    private readonly ICustomerRepository _customerRepository;

    public GetCustomerByIdHandler(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task<CustomerDto> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
    {
        var customer = await _customerRepository.GetByIdAsync(request.Id, cancellationToken);
        if (customer == null)
        {
            throw new CustomerNotFoundException(request.Id);
        }

        return new CustomerDto(
            customer.Id,
            customer.Name,
            customer.Email,
            customer.Address?.Street,
            customer.Address?.City,
            customer.Address?.ZipCode,
            customer.CreatedAt
        );
    }
}
