using System.Net.Http.Json;
using NewsAPI.Domain.DTOs.Request;
using NewsAPI.Domain.DTOs.Response;
using NewsAPI.Domain.Interfaces;

namespace NewsAPI.Infra.ExternalServices;

public class APITubeService : IAPITubeService
{
    private readonly HttpClient  _httpClient;
    private readonly IRegeditManager _regeditManager;
    private const string GetAllNewsEndpoint = @"/v1/news/everything";
    
    public APITubeService(HttpClient httpClient, IRegeditManager regeditManager)
    {
        _httpClient = httpClient;
        _regeditManager = regeditManager;

        var uri = _regeditManager.GetAPIAddress();
        _httpClient.BaseAddress = new Uri(uri);
    }
    
    public async Task<NewsResponse> GetNewsAsync(NewsRequest request)
    {
        try
        {
            var url =  $"{GetAllNewsEndpoint}?title={request.title}&language.code={request.language}&per_page={request.pagination}";

            var requestMessage = new HttpRequestMessage(HttpMethod.Get, url);

            requestMessage.Headers.Add("Accept", "application/json");
            requestMessage.Headers.Add("X-API-Key", _regeditManager.GetAPIKey());

            var result = new NewsResponse(Enumerable.Empty<NewsResults>());
            var response = await _httpClient.SendAsync(requestMessage);

            if (response.IsSuccessStatusCode)
                result = await response.Content.ReadFromJsonAsync<NewsResponse>();

            return result;
        }
        catch (Exception e)
        {
            throw new Exception($"Error occured while fetching data: {e.Message}", e); 
        }
    }
}