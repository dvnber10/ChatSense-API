using ChatSense.Infrastructure.DTOs.Conversations;
using ChatSense.Application.Interfaces;
using ChatSense.Domain.Entities;

namespace ChatSense.Infrastructure.Mappers
{
    /// <summary>
    /// Mapper de DTO a entidad Conversation
    /// </summary>
    public class ConversationMapper : IMapper<CreateConversationDTO, Conversation>
    {
        public Conversation Mapper(CreateConversationDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            // Crear una entidad Conversation
            // Nota: La entidad Conversation espera interactionId, pero el DTO recibe ExternalId
            // Por lo tanto, necesitamos crear primero una InteractionIdentity
            var interaction = new InteractionIdentity(dto.Channel, dto.ExternalId);

            var conversation = new Conversation(dto.CompanyId, interaction.Id);

            if (dto.UserId.HasValue)
            {
                interaction.LinkUser(dto.UserId.Value);
            }

            if (dto.UserId != null)
            {
                conversation.AssignUser(dto.UserId.Value);
            }
            return conversation;
        }
    }

    /// <summary>
    /// Mapper de DTO a entidad Message
    /// </summary>
    public class MessageMapper : IMapper<SendMessageDTO, Message>
    {
        public Message Mapper(SendMessageDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            // El usuario envía el mensaje primero
            var message = new Message(
                dto.ConversationId,
                Domain.Enums.MessageSender.User,
                dto.Content
            );

            return message;
        }
    }
}
