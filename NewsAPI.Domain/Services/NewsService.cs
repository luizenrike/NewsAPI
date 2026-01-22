using NewsAPI.Domain.DTOs.Request;
using NewsAPI.Domain.DTOs.Response;
using NewsAPI.Domain.Interfaces;

namespace NewsAPI.Domain.Services;

public class NewsService : INewsService
{
    private readonly ICacheService _cacheService;
    private readonly IAPITubeService _apitubeService;

    public NewsService(ICacheService cacheService, IAPITubeService apiTubeService)
    {
        _cacheService = cacheService;
        _apitubeService = apiTubeService;
    }
    public async Task<NewsResponse> GetNews(NewsRequest request)
    {
        try
        {
            var result = _cacheService.GetData(request);

            if (result != null)
                return result;

            result = await _apitubeService.GetNewsAsync(request);
            _cacheService.SaveData(request, result);
            return result;
        }
        catch (Exception e)
        {
            throw new Exception($"Error occured on service: {e.Message}", e); 
        }
    }
    
}