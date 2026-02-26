using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace ChatSense.Infrastructure.Persistence.Models
{
    public class CompanyModel
    {

        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string WhatsappNumber { get; set; } = null!;
        public string WhatsAppPhoneNumberId { get; set; } = string.Empty;
        public string Description { get; set; } = null!;
        public string PageAccessToken { get; set; } = string.Empty;
        // Relaciones EF
        public UserModel User { get; set; } = null!;



        public ICollection<ProductModel> Products { get; set; } = new List<ProductModel>();

    }
}