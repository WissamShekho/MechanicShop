using MediatR;

namespace MechanicShop.Application.common.Interfaces;

public interface ICachedQuery
{
    public string CacheKey { get; }
    public string[] Tags { get; }
    public TimeSpan Expiration { get; }
}

public interface ICachedQuery<TResponse> : IRequest<TResponse>, ICachedQuery;