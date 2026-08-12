using System.Net.Http.Json;
using SupplementStore.Application.DTOs.Ollama;
using SupplementStore.Application.Interfaces.Services;

namespace SupplementStore.Infrastructure.Services;

public class OllamaService : IAiService
{
    private readonly HttpClient _httpClient;

    public OllamaService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<string> AskAsync(
        string question,
        string? context = null)
    {
        var prompt = $"""
You are a STRICT supplement-only AI assistant.

RULES:
- You must ONLY talk about supplements, nutrition, fitness, and health.
- If question is not related to supplements, respond:
  "I can only answer questions related to supplements and fitness."

CONTEXT FROM DATABASE:
{context}

USER QUESTION:
{question}
""";

        var request = new
        {
            model = "llama3.2:3b",
            prompt = prompt,
            stream = false
        };

        var response = await _httpClient.PostAsJsonAsync(
            "/api/generate",
            request);

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<OllamaResponse>();

        return result?.Response ?? "";
    }
}