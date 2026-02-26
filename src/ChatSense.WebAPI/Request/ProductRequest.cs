using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ChatSense.WebAPI.Request
{
    public class ProductRequest
    {
        public string Name { get; set; } = default!;
        public decimal Price { get; set; }
        public string Description { get; set; } = default!;
        public Guid CompanyId { get; set; }
        public IFormFile Image { get; set; } = default!;
        public int Stock { get; set; }
    }
}