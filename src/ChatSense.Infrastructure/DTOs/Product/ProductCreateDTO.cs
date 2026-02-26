using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ChatSense.Infrastructure.DTOs.Product
{
    public class ProductCreateDTO
    {
        public string Name { get; set; } = default!;
        public decimal Price { get; set; }
        public string Description { get; set; } = default!;
        public Guid CompanyId { get; set; }
        public Stream Image { get; set; } = default!;
        public string IdImage { get; set; } = default!;
        public string ImageUrl { get; set; } = default!;
        public int Stock { get; set; }


    }
}