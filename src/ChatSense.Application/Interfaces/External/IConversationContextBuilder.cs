using ChatSense.Domain.Entities;

namespace ChatSense.Application.Interfaces.External
{
    /// <summary>
    /// Interfaz para construir el contexto dinámico de una conversación
    /// Incluye información de la empresa, productos disponibles, etc.
    /// </summary>
    public interface IConversationContextBuilder
    {
        /// <summary>
        /// Construye el prompt del sistema personalizado para una empresa
        /// </summary>
        Task<string> BuildSystemPrompt(Company company, List<Entity> products);

        /// <summary>
        /// Formatea el catálogo de productos en texto legible
        /// </summary>
        string FormatProductCatalog(List<Entity> products);
    }
}
