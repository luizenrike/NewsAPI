using Microsoft.Extensions.Caching.Memory;
using NewsAPI.Domain.DTOs.Request;
using NewsAPI.Domain.DTOs.Response;
using NewsAPI.Domain.Interfaces;

namespace NewsAPI.Infra.Cache;

public class CacheService : ICacheService
{
    private readonly IMemoryCache _cache;

    public CacheService(IMemoryCache cache)
    {
        _cache =  cache;
    }
    
    private string GetHashKey(NewsRequest request)
    {
        return request.title + '_' + request.language + '_' + request.pagination;
    }
    
    public NewsResponse? GetData(NewsRequest request)
    {
        try
        {
            var hshKey = GetHashKey(request);
            return _cache.Get<NewsResponse>(hshKey);
        }
        catch (Exception e)
        {
            throw new Exception($"Error occured while retrieving data: {e.Message}", e); 
        }
    }

    public void SaveData(NewsRequest request, NewsResponse data)
    {
        try
        {
            var hshKey =  GetHashKey(request);
            var options = new MemoryCacheEntryOptions() 
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(5)); 

            _cache.Set(hshKey, data, options);
        }
        catch (Exception e)
        {
            throw new Exception($"Error occured while saving data: {e.Message}", e); 
        }
    }

    public void DeleteData(NewsRequest request)
    {
        try
        {
            var hshKey = GetHashKey(request);
            _cache.Remove(hshKey);
        }
        catch (Exception e)
        {
            throw new Exception($"Error occured while delete data: {e.Message}", e); 
        }
    }
}