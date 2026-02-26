using System.Text.Json;
using ChatSense.Application.Interfaces.External;
using Microsoft.Extensions.Options;

namespace ChatSense.Infrastructure.External
{
    /// <summary>
    /// Implementación del proveedor de IA usando Google Gemini API
    /// </summary>
    public class GeminiService : IAiProvider
    {
        private readonly HttpClient _httpClient;
        private readonly GeminiSettings _settings;

        public string ProviderName => "Google Gemini";

        public GeminiService(HttpClient httpClient, IOptions<GeminiSettings> settings)
        {
            _httpClient = httpClient;
            _settings = settings.Value;

            if (string.IsNullOrEmpty(_settings.ApiKey))
                throw new InvalidOperationException("Google Gemini API key is not configured");
        }

        public async Task<string> GetResponse(string message, List<AiMessage> conversationHistory, string? systemPrompt = null)
        {
            try
            {
                // Preparar el historial de mensajes en formato de Gemini
                var contents = new List<object>();

                // Agregar historial
                foreach (var msg in conversationHistory)
                {
                    contents.Add(new
                    {
                        role = msg.Role == "user" ? "user" : "model",
                        parts = new[] { new { text = msg.Content } }
                    });
                }

                // Agregar el nuevo mensaje
                contents.Add(new
                {
                    role = "user",
                    parts = new[] { new { text = message } }
                });

                // Usar system prompt personalizado o default
                var systemInstructionText = systemPrompt ?? "Eres un asistente de servicio al cliente amable y profesional. Ayuda a los usuarios a encontrar productos adecuados, responde preguntas sobre disponibilidad y realiza transacciones de compra.";

                // Crear la solicitud
                var request = new
                {
                    contents = contents,
                    systemInstruction = new
                    {
                        parts = new[] {
                            new {
                                text = systemInstructionText
                            }
                        }
                    },
                    generationConfig = new
                    {
                        temperature = _settings.Temperature,
                        topP = 0.95,
                        topK = 64,
                        maxOutputTokens = _settings.MaxTokens,
                        responseMimeType = "text/plain"
                    }
                };

                var content = new StringContent(
                    JsonSerializer.Serialize(request),
                    System.Text.Encoding.UTF8,
                    "application/json"
                );

                // Hacer la solicitud a Google Gemini
                var url = $"https://generativelanguage.googleapis.com/v1beta/models/{_settings.Model}:generateContent?key={_settings.ApiKey}";
                var response = await _httpClient.PostAsync(url, content);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new InvalidOperationException($"Google Gemini API error: {response.StatusCode} - {errorContent}");
                }

                var responseContent = await response.Content.ReadAsStringAsync();
                var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                using var jsonDoc = JsonDocument.Parse(responseContent);
                var root = jsonDoc.RootElement;

                // Extraer la respuesta
                if (root.TryGetProperty("candidates", out var candidates) && candidates.GetArrayLength() > 0)
                {
                    var firstCandidate = candidates[0];
                    if (firstCandidate.TryGetProperty("content", out var contentObj) &&
                        contentObj.TryGetProperty("parts", out var parts) && parts.GetArrayLength() > 0)
                    {
                        var firstPart = parts[0];
                        if (firstPart.TryGetProperty("text", out var textElement))
                        {
                            return textElement.GetString() ?? "No response received";
                        }
                    }
                }

                throw new InvalidOperationException("Unexpected Google Gemini API response format");
            }
            catch (HttpRequestException ex)
            {
                throw new InvalidOperationException($"Error calling Google Gemini API: {ex.Message}", ex);
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException($"Error parsing Google Gemini response: {ex.Message}", ex);
            }
        }
    }

    /// <summary>
    /// Configuración necesaria para Google Gemini
    /// </summary>
    public class GeminiSettings
    {
        public string ApiKey { get; set; } = string.Empty;
        public string Model { get; set; } = "gemini-2.0-flash";
        public double Temperature { get; set; } = 0.7;
        public int MaxTokens { get; set; } = 4096;
    }
}
