using ChatSense.Application.Interfaces;
using ChatSense.Domain.Entities;
using ChatSense.Infrastructure.DTOs.Conversations;

namespace ChatSense.Infrastructure.Mappers
{
    /// <summary>
    /// Mapper de DTO a entidad Order
    /// </summary>
    public class OrderMapper : IMapper<CreateOrderFromChatDTO, Order>
    {
        public Order Mapper(CreateOrderFromChatDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            // Calcular el total a partir de los items
            var total = dto.Items.Sum(item => item.UnitPrice * item.Quantity);

            // Crear la orden
            var order = new Order(dto.UserId ?? Guid.Empty, total, dto.CompanyId);

            return order;
        }
    }
}
