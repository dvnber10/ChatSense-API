using ChatSense.Application.Interfaces.IPresenter;
using ChatSense.Domain.Entities;
using ChatSense.Infrastructure.DTOs.Conversations;

namespace ChatSense.Infrastructure.Presenters
{
    /// <summary>
    /// Presenter para convertir Order a OrderResponseDTO
    /// </summary>
    public class OrderPresenter : IPresenter<Order, OrderResponseDTO>
    {
        public OrderResponseDTO PrepareViewModel(Order order)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));

            return new OrderResponseDTO
            {
                OrderId = order.Id,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                PaymentLink = order.PaymentLink
            };
        }
    }
}
