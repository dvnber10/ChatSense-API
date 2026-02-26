using ChatSense.Infrastructure.DTOs.Conversations;
using ChatSense.Application.Interfaces.IPresenter;
using ChatSense.Domain.Entities;

namespace ChatSense.Infrastructure.Presenters
{
    /// <summary>
    /// Presenter para convertir Conversation a ConversationDTO
    /// </summary>
    public class ConversationPresenter : IPresenter<Conversation, ConversationDTO>
    {
        public ConversationDTO PrepareViewModel(Conversation entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            return new ConversationDTO
            {
                Id = entity.Id,
                CompanyId = entity.CompanyId,
                State = entity.State,
                StartUp = entity.StartUp,
                EndUp = entity.EndUp,

            };
        }
    }

    /// <summary>
    /// Presenter para convertir Message a MessageDTO
    /// </summary>
    public class MessagePresenter : IPresenter<Message, MessageDTO>
    {
        public MessageDTO PrepareViewModel(Message entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            return new MessageDTO
            {
                Id = entity.Id,
                ConversationId = entity.ConversationId,
                Sender = entity.Sender,
                Content = entity.Content,
                CreatedAt = entity.SentAt
            };
        }
    }
}
