using NewsAPI.Domain.DTOs.Request;
using NewsAPI.Domain.DTOs.Response;

namespace NewsAPI.Domain.Interfaces;

public interface ICacheService
{
    NewsResponse? GetData(NewsRequest request);
    void SaveData(NewsRequest request,  NewsResponse data);
    void DeleteData(NewsRequest request);
}