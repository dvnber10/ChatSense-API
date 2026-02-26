using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ChatSense.Infrastructure.DTOs.Conversations;
using ChatSense.Application.Interfaces.IProcessor;
using ChatSense.Domain.Enums;

namespace ChatSense.Infrastructure.Processor
{
    /// <summary>
    /// Procesador para validar y preparar CreateConversationDTO antes de enviarlo al Use Case
    /// </summary>
    public class CreateConversationProcessor : IPreProcessor<CreateConversationDTO>
    {
        public async Task<CreateConversationDTO> Process(CreateConversationDTO request)
        {
            await Task.Delay(0); // Simular procesamiento asincrónico

            if (request == null)
                throw new ArgumentNullException(nameof(request));

            // Validar que la compañía existe
            if (request.CompanyId == Guid.Empty)
                throw new InvalidOperationException("CompanyId no puede estar vacío");

            // Validar ExternalId según el canal
            if (string.IsNullOrWhiteSpace(request.ExternalId))
                throw new InvalidOperationException("ExternalId es requerido para identificar al usuario");
            // Normalizar ExternalId (ej: número de WhatsApp)
            if (request.Channel == ChannelType.WhatsApp)
            {
                request.ExternalId = NormalizePhoneNumber(request.ExternalId);
            }

            return request;
        }

        private string NormalizePhoneNumber(string phoneNumber)
        {
            // Remover espacios y caracteres especiales
            var normalized = System.Text.RegularExpressions.Regex.Replace(phoneNumber, @"[^\d+]", "");

            // Asegurar que comienza con +
            if (!normalized.StartsWith("+"))
                normalized = $"+{normalized}";

            return normalized;
        }
    }

    /// <summary>
    /// Procesador para validar y preparar SendMessageDTO antes de enviarlo al Use Case
    /// </summary>
    public class SendMessageProcessor : IPreProcessor<SendMessageDTO>
    {
        public async Task<SendMessageDTO> Process(SendMessageDTO request)
        {
            await Task.Delay(0);

            if (request == null)
                throw new ArgumentNullException(nameof(request));

            // Validar conversación
            if (request.ConversationId == Guid.Empty)
                throw new InvalidOperationException("ConversationId no puede estar vacío");

            // Validar contenido del mensaje
            if (string.IsNullOrWhiteSpace(request.Content))
                throw new InvalidOperationException("El mensaje no puede estar vacío");

            // Limitar longitud del mensaje
            const int maxLength = 4096;
            if (request.Content.Length > maxLength)
                request.Content = request.Content.Substring(0, maxLength);

            // Trimear espacios en blanco
            request.Content = request.Content.Trim();

            return request;
        }
    }

    /// <summary>
    /// Procesador para validar CreateOrderFromChatDTO
    /// </summary>
    public class CreateOrderFromChatProcessor : IPreProcessor<CreateOrderFromChatDTO>
    {
        public async Task<CreateOrderFromChatDTO> Process(CreateOrderFromChatDTO request)
        {
            await Task.Delay(0);

            if (request == null)
                throw new ArgumentNullException(nameof(request));

            // Validar conversación
            if (request.ConversationId == Guid.Empty)
                throw new InvalidOperationException("ConversationId no puede estar vacío");

            // Validar items
            if (request.Items == null || request.Items.Count == 0)
                throw new InvalidOperationException("La orden debe contener al menos un artículo");

            // Validar cada item
            foreach (var item in request.Items)
            {
                if (item.ProductId == Guid.Empty)
                    throw new InvalidOperationException("ProductId no puede estar vacío");

                if (item.Quantity <= 0)
                    throw new InvalidOperationException("Quantity debe ser mayor a 0");

                if (item.UnitPrice <= 0)
                    throw new InvalidOperationException("UnitPrice debe ser mayor a 0");
            }

            // Validar moneda
            if (string.IsNullOrWhiteSpace(request.Currency))
                request.Currency = "USD";

            return request;
        }
    }
}
