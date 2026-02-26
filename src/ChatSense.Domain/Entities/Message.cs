using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ChatSense.Domain.Enums;

namespace ChatSense.Domain.Entities
{
    public class Message
    {
        public Guid Id { get; private set; }
        public Guid ConversationId { get; private set; }

        public MessageSender Sender { get; private set; }
        public string Content { get; private set; } = string.Empty;
        public DateTime SentAt { get; private set; }

        public Message() { }

        public Message(Guid conversationId, MessageSender sender, string content)
        {
            Id = Guid.NewGuid();
            ConversationId = conversationId;
            Sender = sender;
            Content = content;
            SentAt = DateTime.UtcNow;
        }

        public static Message FromDatabaseModel(Guid id, Guid conversationId, MessageSender sender, string content, DateTime sentAt)
        {
            var message = new Message();
            typeof(Message).GetProperty(nameof(Id))?.SetValue(message, id);
            typeof(Message).GetProperty(nameof(ConversationId))?.SetValue(message, conversationId);
            typeof(Message).GetProperty(nameof(Sender))?.SetValue(message, sender);
            typeof(Message).GetProperty(nameof(Content))?.SetValue(message, content);
            typeof(Message).GetProperty(nameof(SentAt))?.SetValue(message, sentAt);
            return message;
        }
    }

}