using NewsAPI.Domain.DTOs.Request;
using NewsAPI.Domain.DTOs.Response;

namespace NewsAPI.Domain.Interfaces;

public interface INewsService
{
    Task<NewsResponse> GetNews(NewsRequest request);
}