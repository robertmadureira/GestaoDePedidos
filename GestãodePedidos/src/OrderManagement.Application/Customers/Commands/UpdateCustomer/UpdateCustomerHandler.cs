using MediatR;
using OrderManagement.Application.Common.Interfaces;
using OrderManagement.Domain.Exceptions;
using OrderManagement.Domain.Repositories;
using OrderManagement.Domain.ValueObjects;
using System.Threading;
using System.Threading.Tasks;

namespace OrderManagement.Application.Customers.Commands.UpdateCustomer;

public class UpdateCustomerHandler : IRequestHandler<UpdateCustomerCommand>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateCustomerHandler(ICustomerRepository customerRepository, IUnitOfWork unitOfWork)
    {
        _customerRepository = customerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await _customerRepository.GetByIdAsync(request.Id, cancellationToken);
        if (customer == null)
        {
            throw new CustomerNotFoundException(request.Id);
        }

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

        customer.Update(request.Name, request.Email, address);
        _customerRepository.Update(customer);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
