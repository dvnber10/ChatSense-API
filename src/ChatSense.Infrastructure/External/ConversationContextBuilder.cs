using ChatSense.Application.Interfaces.External;
using ChatSense.Domain.Entities;
using System.Text;

namespace ChatSense.Infrastructure.External
{
    /// <summary>
    /// Servicio que construye contextos dinámicos para conversaciones
    /// Personaliza el prompt según la empresa y sus productos
    /// </summary>
    public class ConversationContextBuilder : IConversationContextBuilder
    {
        /// <summary>
        /// Construye un prompt del sistema personalizado que incluye:
        /// - Información de la empresa
        /// - Catálogo de productos
        /// - Instrucciones para atender al cliente
        /// - Instrucciones para procesar órdenes
        /// </summary>
        public async Task<string> BuildSystemPrompt(Company company, List<Entity> products)
        {
            await Task.CompletedTask;

            var sb = new StringBuilder();

            sb.AppendLine($"Eres un asistente de servicio al cliente para {company.Name}.");
            sb.AppendLine();

            if (!string.IsNullOrWhiteSpace(company.Description))
            {
                sb.AppendLine($"Descripción de la empresa: {company.Description}");
                sb.AppendLine();
            }

            sb.AppendLine("=== CATÁLOGO DE PRODUCTOS DISPONIBLES ===");
            sb.AppendLine(FormatProductCatalog(products));
            sb.AppendLine();

            sb.AppendLine("=== INSTRUCCIONES PARA ATENDER AL CLIENTE ===");
            sb.AppendLine("1. Sé amable, profesional y helpful");
            sb.AppendLine("2. Responde SOLO con productos que existen en el catálogo anterior");
            sb.AppendLine("3. Si el cliente pregunta por un producto que no existe, sugiere alternativas similares");
            sb.AppendLine("4. Proporciona información detallada sobre precios, descripción y disponibilidad");
            sb.AppendLine("5. Respeta siempre el stock disponible - nunca prometas cantidad mayor al stock");
            sb.AppendLine("6. Si no estás seguro, consulta nuevamente el catálogo");
            sb.AppendLine("7. responde de la forma mas corta y concisa posible");
            sb.AppendLine();

            sb.AppendLine("=== INSTRUCCIONES PARA PROCESAR ÓRDENES ===");
            sb.AppendLine("8. Para procesar órdenes, sigue estos pasos:");
            sb.AppendLine("   a. Solo da la informacion del los productos");
            sb.AppendLine("   b. No crees nuevos productos ni modifiques el catálogo");
            sb.AppendLine("   c. Asegúrate de que todos los productos solicitados estén en el catálogo");
            sb.AppendLine("   d. No agregues productos fuera del catálogo");
            sb.AppendLine("   e. Si el cliente quiere más cantidad de la disponible, avísale amablemente");

            return sb.ToString();
        }

        /// <summary>
        /// Formatea la lista de productos en un texto legible para el IA
        /// </summary>
        public string FormatProductCatalog(List<Entity> products)
        {
            if (products == null || products.Count == 0)
            {
                return "No hay productos disponibles en este momento.";
            }

            var sb = new StringBuilder();

            foreach (var product in products)
            {
                sb.AppendLine($"• {product.Name}");
                sb.AppendLine($"  Precio: ${product.Price:F2}");
                sb.AppendLine($"  Descripción: {product.Description}");
                sb.AppendLine($"  Stock disponible: {product.Stock} unidades");
                sb.AppendLine();
            }

            return sb.ToString();
        }
    }
}
