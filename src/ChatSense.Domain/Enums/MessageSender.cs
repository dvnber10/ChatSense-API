namespace ChatSense.Domain.Enums
{
    public enum MessageSender
    {
        User,        // Mensaje escrito por la persona (web o whatsapp)
        Bot,         // Respuesta automática del chatbot
        Agent,       // Humano (soporte, ventas, operador)
        System        // Mensajes internos (estado, eventos, logs visibles)
    }
}