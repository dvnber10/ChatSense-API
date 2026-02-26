using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ChatSense.Application.Interfaces.IRepo;
using ChatSense.Domain.Entities;
using ChatSense.Infrastructure.Persistence;
using ChatSense.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatSense.Infrastructure.Repositories
{
    /// <summary>
    /// Repositorio para la entidad Order
    /// </summary>
    public class OrderRepo : ICrudRepo<Order>
    {
        private readonly ChatSenseDbContext _context;

        public OrderRepo(ChatSenseDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> Create(Order entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            var orderModel = new OrderModel
            {
                Id = entity.Id,
                UserId = entity.UserId,
                TotalAmount = entity.TotalAmount,
                Status = entity.Status,
                PaymentLink = entity.PaymentLink
            };

            await _context.Orders.AddAsync(orderModel);
            await _context.SaveChangesAsync();
            return entity.Id;
        }

        public async Task<List<Order>> GetAll()
        {
            return await _context.Orders
                .Select(x => Order.FromDatabaseModel(
                    x.Id,
                    x.UserId,
                    x.TotalAmount,
                    x.Status,
                    x.PaymentLink ?? string.Empty))
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Order> GetById(Guid id)
        {
            var orderModel = await _context.Orders
                .Where(o => o.Id == id)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (orderModel == null)
                throw new KeyNotFoundException($"Order with id {id} not found");

            return Order.FromDatabaseModel(
                orderModel.Id,
                orderModel.UserId,
                orderModel.TotalAmount,
                orderModel.Status,
                orderModel.PaymentLink ?? string.Empty);
        }

        public async Task<bool> Update(Guid id, Order entity)
        {
            var orderModel = await _context.Orders.FindAsync(id);
            if (orderModel == null)
                return false;

            orderModel.PaymentLink = entity.PaymentLink;

            _context.Orders.Update(orderModel);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> Delete(Guid id)
        {
            var orderModel = await _context.Orders.FindAsync(id);
            if (orderModel == null)
                return false;

            _context.Orders.Remove(orderModel);
            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Obtiene todas las órdenes de un usuario
        /// </summary>
        public async Task<List<Order>> GetByUserId(Guid userId)
        {
            return await _context.Orders
                .Where(o => o.UserId == userId)
                .Select(x => Order.FromDatabaseModel(
                    x.Id,
                    x.UserId,
                    x.TotalAmount,
                    x.Status,
                    x.PaymentLink ?? string.Empty))
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
