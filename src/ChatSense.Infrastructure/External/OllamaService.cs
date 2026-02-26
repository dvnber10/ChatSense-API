using System.Text.Json;
using ChatSense.Application.Interfaces.External;
using Microsoft.Extensions.Options;

namespace ChatSense.Infrastructure.External
{
    public class OllamaSettings
    {
        public string Url { get; set; } = "http://localhost:11434";
        public string Model { get; set; } = "mistral";
    }

    /// <summary>
    /// Implementación del proveedor de IA usando Ollama (local)
    /// </summary>
    public class OllamaService : IAiProvider
    {
        private readonly HttpClient _httpClient;
        private readonly OllamaSettings _settings;

        public string ProviderName => "Ollama (Local)";

        public OllamaService(HttpClient httpClient, IOptions<OllamaSettings> options)
        {
            _httpClient = httpClient;
            _settings = options.Value;
        }

        public async Task<string> GetResponse(string message, List<AiMessage> conversationHistory, string? systemPrompt = null)
        {
            try
            {
                // Preparar mensajes
                var messages = new List<object>();

                // Agregar system prompt si se proporciona
                if (!string.IsNullOrWhiteSpace(systemPrompt))
                {
                    messages.Add(new { role = "system", content = systemPrompt });
                }

                // Agregar historial
                foreach (var msg in conversationHistory)
                {
                    messages.Add(new { role = msg.Role, content = msg.Content });
                }

                // Agregar nuevo mensaje
                messages.Add(new { role = "user", content = message });

                // Crear solicitud
                var request = new
                {
                    model = _settings.Model,
                    messages = messages,
                    stream = false,
                    temperature = 0.7
                };

                var content = new StringContent(
                    JsonSerializer.Serialize(request),
                    System.Text.Encoding.UTF8,
                    "application/json"
                );

                // Llamar Ollama
                var response = await _httpClient.PostAsync($"{_settings.Url}/api/chat", content);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new InvalidOperationException($"Ollama API error: {response.StatusCode} - {errorContent}");
                }

                var responseContent = await response.Content.ReadAsStringAsync();
                var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                using var jsonDoc = JsonDocument.Parse(responseContent);
                var root = jsonDoc.RootElement;

                // Extraer respuesta
                if (root.TryGetProperty("message", out var messageObj) &&
                    messageObj.TryGetProperty("content", out var textElement))
                {
                    return textElement.GetString() ?? "No response received";
                }

                throw new InvalidOperationException("Unexpected Ollama API response format");
            }
            catch (HttpRequestException ex)
            {
                throw new InvalidOperationException($"Error calling Ollama API: {ex.Message}", ex);
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException($"Error parsing Ollama response: {ex.Message}", ex);
            }
        }
    }
}
