using Microsoft.AspNetCore.Mvc;
using NewsAPI.Domain.DTOs.Request;
using NewsAPI.Domain.Interfaces;

namespace NewsAPI.Controllers;

[ApiController]
[Route("[controller]")]

public class NewsAPIController : ControllerBase
{
    private readonly INewsService _newsService;
    public NewsAPIController(INewsService newsService)
    {
        _newsService = newsService;
    }
    
    [HttpPost()]
    public async Task<ActionResult> GetAllNews(NewsRequest request)
    {
        var result = await _newsService.GetNews(request);
        return Ok(result);
    }
}