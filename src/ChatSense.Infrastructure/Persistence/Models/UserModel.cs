using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using ChatSense.Domain.Enums;

namespace ChatSense.Infrastructure.Persistence.Models
{
    public class UserModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public RoleType Role { get; set; }
        public UserStatus Status { get; set; }

        public ICollection<CompanyModel> Companies { get; set; } = new List<CompanyModel>();
        public ICollection<ConversationModel> Conversations { get; set; } = new List<ConversationModel>();

    }
}