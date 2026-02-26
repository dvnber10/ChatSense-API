using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ChatSense.Domain.Entities
{
    public class Company
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string WhatsAppNumber { get; set; } = string.Empty;
        public string WhatsAppPhoneNumberId { get; set; } = string.Empty;
        public string PageAccessToken { get; set; } = string.Empty;
        public bool IsActive { get; private set; }
        public readonly List<Entity> _products = new();
        public IReadOnlyCollection<Entity> Products => _products;

        public Company()
        {

        }
        public Company(string name, string description, string phone, Guid id, string WhatsAppPhoneId, string AccessToken)
        {
            Id = Guid.NewGuid();
            Name = name;
            UserId = id;
            Description = description;
            WhatsAppNumber = phone;
            WhatsAppPhoneNumberId = WhatsAppPhoneId;
            PageAccessToken = AccessToken;
        }

        public void SetWhatsAppPhoneNumberId(string phoneNumberId)
        {
            WhatsAppPhoneNumberId = phoneNumberId;
        }


    }

}