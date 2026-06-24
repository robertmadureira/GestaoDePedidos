using MediatR;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace OrderManagement.Application.Common.Behaviors;

public class TracingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private static readonly ActivitySource ActivitySource = new("OrderManagement.Application");

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        using var activity = ActivitySource.StartActivity(requestName);

        if (activity != null)
        {
            activity.SetTag("application.request.type", typeof(TRequest).FullName);
        }

        return await next();
    }
}
