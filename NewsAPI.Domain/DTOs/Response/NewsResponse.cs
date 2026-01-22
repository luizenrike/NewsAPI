namespace NewsAPI.Domain.DTOs.Response;

public record NewsResponse(
    IEnumerable<NewsResults> results);
    
public record NewsResults(
    string title,
    string description);