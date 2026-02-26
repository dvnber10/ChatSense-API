using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using ChatSense.Domain.Enums;

namespace ChatSense.Infrastructure.Persistence.Models
{
    public class ConversationModel
    {
        public Guid Id { get; set; }
        public Guid? UserId { get; set; }
        public Guid CompanyId { get; set; }
        public ConversationState State { get; set; }
        public ChannelType type { get; set; }
        public DateTime StartUp { get; set; }
        public DateTime? EndUp { get; set; }

        public ICollection<MessageModel> Messages { get; set; } = new List<MessageModel>();

    }
}