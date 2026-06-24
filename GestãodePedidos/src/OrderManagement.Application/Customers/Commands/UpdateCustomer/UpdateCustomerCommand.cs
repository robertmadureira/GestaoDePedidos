using MediatR;
using System;

namespace OrderManagement.Application.Customers.Commands.UpdateCustomer;

public record UpdateCustomerCommand(
    Guid Id,
    string Name,
    string Email,
    string? Street,
    string? City,
    string? ZipCode
) : IRequest;
