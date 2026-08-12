using System.Text.Json.Serialization;

namespace SupplementStore.Application.DTOs.Ollama;

public class OllamaResponse
{
    [JsonPropertyName("response")]
    public string Response { get; set; } = string.Empty;
}