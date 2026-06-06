namespace Mvc2.Api.Core
{
    public interface IMediator
    {
        Task<object?> Send(object request, CancellationToken ct = default);
    }

}
