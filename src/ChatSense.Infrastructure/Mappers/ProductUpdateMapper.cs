using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ChatSense.Application.Interfaces;
using ChatSense.Domain.Entities;
using ChatSense.Infrastructure.DTOs.Product;

namespace ChatSense.Infrastructure.Mappers
{
    public class ProductUpdateMapper : IMapper<ProductUpdateDTO, Entity>
    {
        public Entity Mapper(ProductUpdateDTO dto)
        {
            return new Entity
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price
            };
        }
    }
}