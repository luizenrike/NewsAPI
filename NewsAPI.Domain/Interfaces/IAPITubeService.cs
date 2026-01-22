using NewsAPI.Domain.DTOs.Request;
using NewsAPI.Domain.DTOs.Response;

namespace NewsAPI.Domain.Interfaces;

public interface IAPITubeService
{
    Task<NewsResponse> GetNewsAsync(NewsRequest request);
}