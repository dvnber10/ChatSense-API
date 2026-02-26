namespace ChatSense.Application.Interfaces.External
{
    /// <summary>
    /// Interface para integración con WhatsApp
    /// </summary>
    public interface IWhatsAppService
    {
        /// <summary>
        /// Envía un mensaje por WhatsApp
        /// </summary>
        /// <param name="phoneNumber">Número de teléfono (con código de país)</param>
        /// <param name="message">Contenido del mensaje</param>
        /// <returns>ID del mensaje enviado</returns>
        Task<string> SendMessage(string phoneNumber, string message);

        /// <summary>
        /// Valida que un número de WhatsApp es válido
        /// </summary>
        /// <param name="phoneNumber">Número a validar</param>
        /// <returns>True si es válido</returns>
        Task<bool> ValidatePhoneNumber(string phoneNumber);
    }
}
