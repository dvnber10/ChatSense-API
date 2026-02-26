using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ChatSense.Application.DTOs.Response;
using ChatSense.Application.Interfaces.IPresenter;
using ChatSense.Domain.Entities;

namespace ChatSense.Infrastructure.Presenters
{
    public class ProductPresenter : IPresenter<Entity, ProductViewModel>
    {
        public ProductViewModel PrepareViewModel(Entity entity)
        {
            return new ProductViewModel
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description,
                Price = entity.Price,
                ImageUrl = entity.Image,
                ImageId = entity.ImageId,
                Stock = entity.Stock
            };
        }
    }
}