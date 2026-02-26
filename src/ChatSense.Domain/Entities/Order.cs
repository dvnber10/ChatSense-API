using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ChatSense.Domain.Enums;

namespace ChatSense.Domain.Entities
{
    public class Order
    {
        public Guid Id { get; private set; }
        public Guid UserId { get; private set; }
        public Guid CompanyId { get; private set; }
        public decimal TotalAmount { get; private set; }
        public OrderStatus Status { get; private set; }
        public string PaymentLink { get; private set; } = string.Empty;

        private Order() { }

        public Order(Guid userId, decimal total, Guid companyId)
        {
            Id = Guid.NewGuid();
            UserId = userId;
            TotalAmount = total;
            CompanyId = companyId;
            Status = OrderStatus.Created;
        }

        public void SetPaymentLink(string link)
        {
            PaymentLink = link;
            Status = OrderStatus.PaymentPending;
        }

        public void MarkAsPaid()
        {
            Status = OrderStatus.Paid;
        }

        public static Order FromDatabaseModel(Guid id, Guid userId, decimal totalAmount, OrderStatus status, string paymentLink)
        {
            var order = new Order();
            typeof(Order).GetProperty(nameof(Id))?.SetValue(order, id);
            typeof(Order).GetProperty(nameof(UserId))?.SetValue(order, userId);
            typeof(Order).GetProperty(nameof(TotalAmount))?.SetValue(order, totalAmount);
            typeof(Order).GetProperty(nameof(Status))?.SetValue(order, status);
            typeof(Order).GetProperty(nameof(PaymentLink))?.SetValue(order, paymentLink);
            return order;
        }
    }

}