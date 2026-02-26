using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ChatSense.Domain.Entities
{
    public class Entity
    {
        public Guid Id { get; set; }
        public Guid CompanyId { get; set; }
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
        public string Description { get; set; } = null!;
        public string Image { get; set; } = null!;
        public string ImageId { get; set; } = null!;
        public int Stock { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public Entity() { }
        public Entity(string name, decimal price, string description, Guid company_id, string image, int stock, string IdImage)
        {
            Id = Guid.NewGuid();
            CompanyId = company_id;
            Name = name;
            Price = price;
            Description = description;
            Image = image;
            ImageId = IdImage;
            Stock = stock;
            IsActive = true;
        }
        public void SetPrice(decimal price)
        {
            if (price <= 0)
                throw new Exception("El precio debe ser mayor a cero");

            Price = price;
        }

        public void Deactivate()
        {
            IsActive = false;
        }
    }
}