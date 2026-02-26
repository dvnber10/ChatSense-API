using ChatSense.Domain.Enums;

namespace ChatSense.Infrastructure.DTOs.Conversations
{
    /// <summary>
    /// DTO para crear una nueva conversación
    /// </summary>
    public class CreateConversationDTO
    {
        public Guid CompanyId { get; set; }
        public ChannelType Channel { get; set; }
        public string? ExternalId { get; set; } // Número de WhatsApp o sessionId de web
        public Guid? UserId { get; set; } // Opcional, si el usuario ya está autenticado
    }

    /// <summary>
    /// DTO para iniciar o consultar una conversación
    /// </summary>
    public class ConversationDTO
    {
        public Guid Id { get; set; }
        public Guid CompanyId { get; set; }
        public Guid? UserId { get; set; }
        public ChannelType Channel { get; set; }
        public ConversationState State { get; set; }
        public DateTime StartUp { get; set; }
        public DateTime? EndUp { get; set; }
        public List<MessageDTO> Messages { get; set; } = new();
    }

    /// <summary>
    /// DTO para enviar un mensaje
    /// </summary>
    public class SendMessageDTO
    {
        public Guid ConversationId { get; set; }
        public string Content { get; set; } = string.Empty;
        public string? ExternalId { get; set; } // Para identificar al usuario en canales externos
    }

    /// <summary>
    /// DTO para una respuesta de mensaje
    /// </summary>
    public class MessageDTO
    {
        public Guid Id { get; set; }
        public Guid ConversationId { get; set; }
        public MessageSender Sender { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// DTO para respuesta de envío de mensaje con IA
    /// </summary>
    public class MessageResponseDTO
    {
        public Guid MessageId { get; set; }
        public string UserMessage { get; set; } = string.Empty;
        public string AiResponse { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public ConversationState ConversationState { get; set; }
    }

    /// <summary>
    /// DTO para crear una orden y obtener link de pago
    /// </summary>
    public class CreateOrderFromChatDTO
    {
        public Guid ConversationId { get; set; }
        public Guid? UserId { get; set; }
        public Guid CompanyId { get; set; }
        public List<OrderItemDTO> Items { get; set; } = new();
        public string Currency { get; set; } = "USD";
    }

    public class OrderItemDTO
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    /// <summary>
    /// DTO para respuesta de creación de orden
    /// </summary>
    public class OrderResponseDTO
    {
        public Guid OrderId { get; set; }
        public decimal TotalAmount { get; set; }
        public string PaymentLink { get; set; } = string.Empty;
        public OrderStatus Status { get; set; }
    }

    /// <summary>
    /// DTO para mensajes de webhook de WhatsApp
    /// </summary>
    public class WhatsAppWebhookDTO
    {
        public object entry { get; set; } = new();
    }
}
