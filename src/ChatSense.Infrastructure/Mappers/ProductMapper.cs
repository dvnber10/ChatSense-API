using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using ChatSense.Application.Interfaces;
using ChatSense.Domain.Entities;
using ChatSense.Infrastructure.DTOs.Product;

namespace ChatSense.Infrastructure.Mappers
{
    public class ProductMapper : IMapper<ProductCreateDTO, Entity>
    {
        public Entity Mapper(ProductCreateDTO dto)
        {
            return new Entity(dto.Name, dto.Price, dto.Description, dto.CompanyId, dto.ImageUrl, dto.Stock, dto.IdImage);
        }
    }
}