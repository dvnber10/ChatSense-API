using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using ChatSense.Application.Interfaces.External;
using Microsoft.Extensions.Options;

namespace ChatSense.Infrastructure.External
{
    public class MessengerService : IMessengerService
    {
        private readonly HttpClient _httpClient;
        private readonly MessengerSettings _settings;
        private const string MessengerApiBaseUrl = "https://graph.facebook.com/v19.0";

        public MessengerService(HttpClient httpClient, IOptions<MessengerSettings> settings)
        {
            _httpClient = httpClient;
            _settings = settings.Value;

            if (string.IsNullOrEmpty(_settings.PageAccessToken))
                throw new InvalidOperationException("Messenger Page Access Token is not configured");
        }

        public async Task<string> SendMessage(string psid, string message, string accessToken)
        {
            try
            {
                const int maxLimit = 5000;

                // Si el mensaje es menor al límite, enviamos uno solo
                if (message.Length <= maxLimit)
                {
                    return await ExecuteSend(psid, message, accessToken);
                }

                // Si es mayor, lo dividimos
                var chunks = SplitMessage(message, maxLimit);
                string lastMessageId = string.Empty;

                foreach (var chunk in chunks)
                {
                    lastMessageId = await ExecuteSend(psid, chunk, accessToken);
                    // Un pequeño delay para asegurar que Facebook mantenga el orden visual
                    await Task.Delay(300);
                }

                return lastMessageId;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error sending Messenger message: {ex.Message}", ex);
            }
        }

        // MÉTODO PRIVADO: Realiza el posteo real a Meta
        private async Task<string> ExecuteSend(string psid, string text, string accessToken)
        {
            var payload = new
            {
                recipient = new { id = psid },
                message = new { text = text },
                messaging_type = "RESPONSE"
            };

            var content = new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json"
            );

            var url = $"{MessengerApiBaseUrl}/me/messages?access_token={accessToken}";
            var response = await _httpClient.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new InvalidOperationException($"Messenger API error: {errorContent}");
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            using var jsonDoc = JsonDocument.Parse(responseContent);

            if (jsonDoc.RootElement.TryGetProperty("message_id", out var id))
            {
                return id.GetString() ?? Guid.NewGuid().ToString();
            }

            return Guid.NewGuid().ToString();
        }

        // MÉTODO PRIVADO: Divide el texto sin romper palabras
        private List<string> SplitMessage(string str, int chunkSize)
        {
            var chunks = new List<string>();
            int offset = 0;

            while (offset < str.Length)
            {
                if (offset + chunkSize >= str.Length)
                {
                    chunks.Add(str.Substring(offset));
                    break;
                }

                // Buscamos el último espacio o salto de línea para no cortar una palabra a la mitad
                int lastSpace = str.Substring(offset, chunkSize).LastIndexOfAny(new char[] { ' ', '\n', '\r' });
                int cutSize = (lastSpace > 0) ? lastSpace + 1 : chunkSize;

                chunks.Add(str.Substring(offset, cutSize).Trim());
                offset += cutSize;
            }
            return chunks;
        }

    }
    public class MessengerSettings
    {
        public string PageAccessToken { get; set; } = string.Empty;
        public string WebhookToken { get; set; } = string.Empty;
    }
}