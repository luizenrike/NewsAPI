namespace NewsAPI.Domain.DTOs.Request;

public record NewsRequest(string title,
    string language,
    int pagination
    );