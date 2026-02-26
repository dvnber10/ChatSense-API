using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ChatSense.Domain.Enums;

namespace ChatSense.Domain.Entities
{
    public class InteractionIdentity
    {
        public Guid Id { get; private set; }
        public ChannelType Channel { get; private set; }

        // Identificador externo
        public string? ExternalId { get; private set; }
        // WhatsApp: teléfono
        // Web: sessionId / cookie

        public Guid? UserId { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private InteractionIdentity() { }

        public InteractionIdentity(ChannelType channel, string? externalId)
        {
            Id = Guid.NewGuid();
            Channel = channel;
            ExternalId = externalId;
            CreatedAt = DateTime.UtcNow;
        }

        public void LinkUser(Guid userId)
        {
            UserId = userId;
        }

        public bool IsAnonymous() => UserId == null;
    }
}