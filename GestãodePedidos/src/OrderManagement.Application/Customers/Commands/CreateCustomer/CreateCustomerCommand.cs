using MediatR;
using System;

namespace OrderManagement.Application.Customers.Commands.CreateCustomer;

public record CreateCustomerCommand(
    string Name,
    string Email,
    string? Street,
    string? City,
    string? ZipCode
) : IRequest<Guid>;
