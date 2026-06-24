using OrderManagement.Application.Orders.Commands.CreateOrder;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace OrderManagement.Application.Common.Interfaces;

public interface IStockService
{
    Task ReserveAsync(IEnumerable<CreateOrderItemCommand> items, CancellationToken ct);
}
