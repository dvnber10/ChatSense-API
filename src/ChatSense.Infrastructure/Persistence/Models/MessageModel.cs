using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ChatSense.Domain.Enums;

namespace ChatSense.Infrastructure.Persistence.Models
{
    public class MessageModel
    {
        public Guid Id { get; set; }
        public Guid ConversationId { get; set; }
        public ConversationModel Conversation { get; set; } = null!;
        public MessageSender Sender { get; set; }
        public string Content { get; set; } = null!;
        public DateTime CreatedAt { get; set; }

    }
}