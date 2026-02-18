namespace ChatService.Services;

public class AnthropicService : IAnthropicService
{
    private readonly HttpClient _httpClient;

    public AnthropicService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
}
