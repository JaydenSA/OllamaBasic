namespace OllamaBasic.Services;

public class OllamaChatService : IChatService
{
    private readonly HttpClient _httpClient;

    public OllamaChatService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<string> SendMessageAsync(
        string message,
        CancellationToken cancellationToken = default)
    {
        // Creating request being sent to ollama
        var request = new
        {
            model = "qwen3-local",
            prompt = message,
            stream = false
        };

        // Making a call to the httpClient (set in Program - http://localhost:11434)
        var response = await _httpClient.PostAsJsonAsync(
            "/api/generate",
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        // 
        var result =
            await response.Content.ReadFromJsonAsync<OllamaResponse>(
                cancellationToken);

        return result?.Response ?? string.Empty;
    }

    private class OllamaResponse
    {
        public string Response { get; set; } = string.Empty;
    }
}