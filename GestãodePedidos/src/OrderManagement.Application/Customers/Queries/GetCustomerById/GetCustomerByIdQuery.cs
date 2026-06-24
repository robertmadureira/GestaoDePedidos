using MediatR;
using OrderManagement.Application.Customers.Common;
using System;

namespace OrderManagement.Application.Customers.Queries.GetCustomerById;

public record GetCustomerByIdQuery(Guid Id) : IRequest<CustomerDto>;
