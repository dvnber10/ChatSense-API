namespace ChatSense.Application.Interfaces.External
{
    /// <summary>
    /// Interface genérica para proveedores de IA.
    /// Permite usar cualquier proveedor de IA (Deepseek, ChatGPT, etc.)
    /// </summary>
    public interface IAiProvider
    {
        /// <summary>
        /// Envía un mensaje a la IA y obtiene una respuesta.
        /// </summary>
        /// <param name="message">El mensaje del usuario</param>
        /// <param name="conversationHistory">Historial de la conversación para contexto</param>
        /// <param name="systemPrompt">Prompt del sistema personalizado (opcional)</param>
        /// <returns>La respuesta de la IA</returns>
        Task<string> GetResponse(string message, List<AiMessage> conversationHistory, string? systemPrompt = null);

        /// <summary>
        /// Obtiene el nombre del proveedor de IA
        /// </summary>
        string ProviderName { get; }
    }

    /// <summary>
    /// Representa un mensaje en el historial de conversación de IA
    /// </summary>
    public class AiMessage
    {
        public string Role { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;

        public AiMessage() { }

        public AiMessage(string role, string content)
        {
            Role = role;
            Content = content;
        }
    }
}
