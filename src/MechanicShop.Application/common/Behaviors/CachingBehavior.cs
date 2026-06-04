using MechanicShop.Application.common.Interfaces;
using MechanicShop.Domain.Common.Results.Interfaces;
using MediatR;
using Microsoft.Extensions.Caching.Hybrid;

namespace MechanicShop.Application.common.Behaviors;

public sealed class CachingBehavior<TRequest, TResponse>
: IPipelineBehavior<TRequest, TResponse>
where TRequest : ICachedQuery
where TResponse : IResult
{
    private HybridCache _cache;
    public CachingBehavior(HybridCache cache)
    {
        _cache = cache;
    }

    public async Task<TResponse> Handle(TRequest request,
                                  RequestHandlerDelegate<TResponse> next,
                                  CancellationToken ct)
    {
        var result = await _cache.GetOrCreateAsync(
        request.CacheKey,
        _ => new ValueTask<TResponse>((TResponse)(object)null!), // ترجع null بشكل آمن وصريح
        new HybridCacheEntryOptions
        {
            LocalCacheExpiration = TimeSpan.FromMinutes(1),
            Expiration = request.Expiration,
            Flags = HybridCacheEntryFlags.DisableUnderlyingData
        },
        request.Tags,
        ct);

        if (result is null)
        {
            result = await next(ct);

            if (result.IsSuccess)
            {
                await _cache.SetAsync(request.CacheKey, result,
                new HybridCacheEntryOptions
                {
                    LocalCacheExpiration = TimeSpan.FromMinutes(1),
                    Expiration = request.Expiration,
                },
                request.Tags,
                ct);
            }
        }
        return result;
    }
}