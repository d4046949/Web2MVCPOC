using Microsoft.Extensions.DependencyInjection;

namespace Mvc2.Api.Core
{
    public class SimpleMediator : IMediator
    {
        private readonly IServiceProvider _provider;

        public SimpleMediator(IServiceProvider provider)
        {
            _provider = provider;
        }

        public async Task<object?> Send(object request, CancellationToken ct = default)
        {
            var requestType = request.GetType();

            var requestInterface = requestType.GetInterfaces()
                .First(x => x.IsGenericType && x.GetGenericTypeDefinition() == typeof(IRequest<>));

            var responseType = requestInterface.GetGenericArguments()[0];

            var handlerType = typeof(IRequestHandler<,>)
                .MakeGenericType(requestType, responseType);

            var handler = _provider.GetRequiredService(handlerType);

            var method = handlerType.GetMethod("Handle")!;

            var result = method.Invoke(handler, new object[] { request, ct });

            return await (Task<object?>)result!;
        }
    }

}
