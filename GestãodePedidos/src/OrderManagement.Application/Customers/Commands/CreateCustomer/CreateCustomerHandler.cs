using MediatR;
using OrderManagement.Application.Common.Interfaces;
using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Repositories;
using OrderManagement.Domain.ValueObjects;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace OrderManagement.Application.Customers.Commands.CreateCustomer;

public class CreateCustomerHandler : IRequestHandler<CreateCustomerCommand, Guid>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateCustomerHandler(ICustomerRepository customerRepository, IUnitOfWork unitOfWork)
    {
        _customerRepository = customerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        Address? address = null;
        if (!string.IsNullOrWhiteSpace(request.Street) || 
            !string.IsNullOrWhiteSpace(request.City) || 
            !string.IsNullOrWhiteSpace(request.ZipCode))
        {
            address = new Address(
                request.Street ?? string.Empty,
                request.City ?? string.Empty,
                request.ZipCode ?? string.Empty
            );
        }

        var customerId = Guid.NewGuid();
        var customer = new Customer(customerId, request.Name, request.Email, address);

        await _customerRepository.AddAsync(customer, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return customerId;
    }
}
