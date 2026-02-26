using System.Text.Json;
using ChatSense.Application.Interfaces.External;
using Microsoft.Extensions.Options;

namespace ChatSense.Infrastructure.External
{
    /// <summary>
    /// Implementación del servicio de integración con WhatsApp
    /// Usa la API de WhatsApp Business
    /// </summary>
    public class WhatsAppService : IWhatsAppService
    {
        private readonly HttpClient _httpClient;
        private readonly WhatsAppSettings _settings;
        private const string WhatsAppApiBaseUrl = "https://graph.facebook.com/v18.0";

        public WhatsAppService(HttpClient httpClient, IOptions<WhatsAppSettings> settings)
        {
            _httpClient = httpClient;
            _settings = settings.Value;

            if (string.IsNullOrEmpty(_settings.AccessToken))
                throw new InvalidOperationException("WhatsApp Access Token is not configured");
        }

        /// <summary>
        /// Envía un mensaje por WhatsApp
        /// </summary>
        public async Task<string> SendMessage(string phoneNumber, string message)
        {
            try
            {
                // Validar formato del número
                if (!phoneNumber.StartsWith("+"))
                    phoneNumber = $"+{phoneNumber}";

                var payload = new
                {
                    messaging_product = "whatsapp",
                    to = phoneNumber.Replace("+", ""),
                    type = "text",
                    text = new { body = message }
                };

                var content = new StringContent(
                    JsonSerializer.Serialize(payload),
                    System.Text.Encoding.UTF8,
                    "application/json"
                );

                var url = $"{WhatsAppApiBaseUrl}/{_settings.PhoneNumberId}/messages?access_token={_settings.AccessToken}";
                var response = await _httpClient.PostAsync(url, content);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new InvalidOperationException($"WhatsApp API error: {errorContent}");
                }

                var responseContent = await response.Content.ReadAsStringAsync();
                using var jsonDoc = JsonDocument.Parse(responseContent);
                var root = jsonDoc.RootElement;

                if (root.TryGetProperty("messages", out var messages) && messages.GetArrayLength() > 0)
                {
                    var firstMessage = messages[0];
                    if (firstMessage.TryGetProperty("id", out var id))
                    {
                        return id.GetString() ?? Guid.NewGuid().ToString();
                    }
                }

                return Guid.NewGuid().ToString();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error sending WhatsApp message: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Valida que un número de WhatsApp es válido
        /// </summary>
        public async Task<bool> ValidatePhoneNumber(string phoneNumber)
        {
            try
            {
                if (!phoneNumber.StartsWith("+"))
                    phoneNumber = $"+{phoneNumber}";

                // Una validación básica de formato
                // En producción, se podría usar la API de WhatsApp para validar
                return System.Text.RegularExpressions.Regex.IsMatch(phoneNumber, @"^\+\d{10,15}$");
            }
            catch
            {
                return false;
            }
        }
    }

    /// <summary>
    /// Configuración para el servicio de WhatsApp
    /// </summary>
    public class WhatsAppSettings
    {
        public string AccessToken { get; set; } = string.Empty;
        public string PhoneNumberId { get; set; } = string.Empty;
        public string BusinessAccountId { get; set; } = string.Empty;
        public string WebhookToken { get; set; } = string.Empty;
    }
}
