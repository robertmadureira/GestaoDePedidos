using MediatR;
using OrderManagement.Application.Common.Interfaces;
using OrderManagement.Domain.Exceptions;
using OrderManagement.Domain.Repositories;
using System.Threading;
using System.Threading.Tasks;

namespace OrderManagement.Application.Products.Commands.UpdateStock;

public class UpdateStockHandler : IRequestHandler<UpdateStockCommand>
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateStockHandler(IProductRepository productRepository, IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(UpdateStockCommand request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.Id, cancellationToken);
        if (product == null)
        {
            throw new ProductNotFoundException(request.Id);
        }

        product.UpdateStock(request.NewQuantity);
        _productRepository.Update(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
