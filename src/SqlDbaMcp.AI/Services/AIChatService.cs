using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using SqlDbaMcp.AI.Options;

namespace SqlDbaMcp.AI.Services;

public sealed class AIChatService : IAIChatService
{
    private readonly HttpClient _httpClient;
    private readonly AIOptions _options;

    public AIChatService(
        IHttpClientFactory httpClientFactory,
        IOptions<AIOptions> options)
    {
        _httpClient = httpClientFactory.CreateClient();
        _options = options.Value;
    }

    public async Task<string> AskAsync(
        string prompt,
        CancellationToken cancellationToken = default)
    {
        // Configure headers
        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", _options.ApiKey);

        _httpClient.DefaultRequestHeaders.Remove("X-GitHub-Api-Version");
        _httpClient.DefaultRequestHeaders.Add(
            "X-GitHub-Api-Version",
            "2022-11-28");

        _httpClient.DefaultRequestHeaders.Accept.Clear();
        _httpClient.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));

        // Create request body
        var request = new
        {
            model = _options.Model,
           messages = new object[]
{
    new
    {
        role = "system",
        content = "You are a SQL DBA assistant. Respond with only the final answer. Never include reasoning, thinking, or <think> tags."
    },
    new
    {
        role = "user",
        content = prompt
    }
},
            temperature = 0.7,
            max_tokens = 200
        };

        var json = JsonSerializer.Serialize(request);

        // Send request
        using var response = await _httpClient.PostAsync(
            $"{_options.Endpoint}/inference/chat/completions",
            new StringContent(json, Encoding.UTF8, "application/json"),
            cancellationToken);

        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception(
                $"GitHub Models Error ({(int)response.StatusCode})\n\n{responseBody}");
        }

        using var document = JsonDocument.Parse(responseBody);

        var content = document
            .RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString() ?? string.Empty;

        // Remove reasoning blocks if present
        if (content.Contains("<think>", StringComparison.OrdinalIgnoreCase))
        {
            var end = content.IndexOf("</think>", StringComparison.OrdinalIgnoreCase);

            if (end >= 0)
            {
                content = content[(end + "</think>".Length)..].Trim();
            }
        }

        return content;
    }
}