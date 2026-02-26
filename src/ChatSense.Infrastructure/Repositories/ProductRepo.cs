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
    public class ProductRepo : ICrudRepo<Entity>
    {
        private readonly ChatSenseDbContext _context;
        public ProductRepo(ChatSenseDbContext context)
        {
            _context = context;
        }
        public async Task<Guid> Create(Entity entity)
        {
            var insert = new ProductModel
            {
                Id = entity.Id,
                CompanyId = entity.CompanyId,
                Description = entity.Description,
                Name = entity.Name,
                Price = entity.Price,
                ImageId = entity.ImageId,
                ImageUrl = entity.Image,
                Stock = entity.Stock,
                IsActive = entity.IsActive
            };
            await _context.Products.AddAsync(insert);
            await _context.SaveChangesAsync();
            return insert.Id;
        }

        public Task<bool> Delete(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<List<Entity>> GetAll()
        {
            throw new NotImplementedException();
        }

        public Task<Entity> GetById(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> Update(Guid id, Entity entity)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Obtiene todos los productos activos de una compañía
        /// </summary>
        public async Task<List<Entity>> GetByCompanyId(Guid companyId)
        {
            var products = await _context.Products
                .Where(p => p.CompanyId == companyId && p.IsActive)
                .Select(p => new Entity
                {
                    Id = p.Id,
                    CompanyId = p.CompanyId,
                    Name = p.Name,
                    Price = p.Price,
                    Description = p.Description,
                    Image = p.ImageUrl,
                    ImageId = p.ImageId,
                    Stock = p.Stock,
                    IsActive = p.IsActive,
                    CreatedAt = p.CreatedAt
                })
                .ToListAsync();
            return products;
        }

        /// <summary>
        /// Actualiza el stock de un producto
        /// </summary>
        public async Task<bool> UpdateStock(Guid productId, int newStock)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null) return false;

            product.Stock = newStock;
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}