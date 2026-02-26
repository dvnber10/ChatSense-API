using System.Text.Json;
using ChatSense.Application.Interfaces.External;
using Microsoft.Extensions.Options;

namespace ChatSense.Infrastructure.External
{
    /// <summary>
    /// Implementación del proveedor de IA usando Deepseek API
    /// </summary>
    public class DeepseekService : IAiProvider
    {
        private readonly HttpClient _httpClient;
        private readonly DeepseekSettings _settings;
        private const string DeepseekApiUrl = "https://api.deepseek.com/v1/chat/completions";

        public string ProviderName => "Deepseek";

        public DeepseekService(HttpClient httpClient, IOptions<DeepseekSettings> settings)
        {
            _httpClient = httpClient;
            _settings = settings.Value;

            if (string.IsNullOrEmpty(_settings.ApiKey))
                throw new InvalidOperationException("Deepseek API key is not configured");
        }

        public async Task<string> GetResponse(string message, List<AiMessage> conversationHistory, string? systemPrompt = null)
        {
            try
            {
                // Preparar el historial de mensajes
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

                // Agregar el nuevo mensaje
                messages.Add(new { role = "user", content = message });

                // Crear la solicitud
                var request = new
                {
                    model = _settings.Model,
                    messages = messages,
                    temperature = _settings.Temperature,
                    max_tokens = _settings.MaxTokens
                };

                var content = new StringContent(
                    JsonSerializer.Serialize(request),
                    System.Text.Encoding.UTF8,
                    "application/json"
                );

                // Agregar header de autorización
                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_settings.ApiKey}");

                // Hacer la solicitud
                var response = await _httpClient.PostAsync(DeepseekApiUrl, content);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                using var jsonDoc = JsonDocument.Parse(responseContent);
                var root = jsonDoc.RootElement;

                // Extraer la respuesta
                if (root.TryGetProperty("choices", out var choices) && choices.GetArrayLength() > 0)
                {
                    var firstChoice = choices[0];
                    if (firstChoice.TryGetProperty("message", out var messageObj) &&
                        messageObj.TryGetProperty("content", out var contentElement))
                    {
                        return contentElement.GetString() ?? "No response received";
                    }
                }

                throw new InvalidOperationException("Unexpected API response format");
            }
            catch (HttpRequestException ex)
            {
                throw new InvalidOperationException($"Error calling Deepseek API: {ex.Message}", ex);
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException($"Error parsing Deepseek response: {ex.Message}", ex);
            }
        }
    }

    /// <summary>
    /// Configuración necesaria para Deepseek
    /// </summary>
    public class DeepseekSettings
    {
        public string ApiKey { get; set; } = string.Empty;
        public string Model { get; set; } = "deepseek-chat";
        public double Temperature { get; set; } = 0.7;
        public int MaxTokens { get; set; } = 4096;
    }
}
