using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ChatSense.Infrastructure.DTOs.Product;

namespace ChatSense.Infrastructure.DTOs.Company
{
    public class CompanyCreateDTO
    {
        public Guid UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string WhatsAppPhoneNumberId { get; set; } = string.Empty;
        public string AccessToken { get; set; } = string.Empty;
        public readonly List<ProductCreateDTO> _products = new();
    }
}