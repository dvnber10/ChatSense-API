using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Channels;
using System.Threading.Tasks;
using ChatSense.Domain.Enums;

namespace ChatSense.Domain.Entities
{
    public class Conversation
    {
        public Guid Id { get; set; }
        public Guid CompanyId { get; set; }
        public Guid InteractionId { get; set; }
        public ConversationState State { get; set; }
        public DateTime StartUp { get; set; }
        public DateTime? EndUp { get; set; }
        public Guid? UserId { get; set; }

        private Conversation()
        {

        }
        public Conversation(Guid companyId, Guid interactionId)
        {
            Id = Guid.NewGuid();
            CompanyId = companyId;
            InteractionId = interactionId;
            State = ConversationState.Started;
            StartUp = DateTime.UtcNow;

        }
        public void AssignUser(Guid userId)
        {
            if (UserId.HasValue)
                throw new InvalidOperationException("User already assigned to conversation");

            UserId = userId;
        }
        public void End()
        {
            if (State == ConversationState.End)
                throw new InvalidOperationException("Conversation already ended");

            State = ConversationState.End;
            EndUp = DateTime.UtcNow;
        }
        public void BrowsingProducts() { State = ConversationState.BrowsingProducts; }
        public void AskingQuestion() { State = ConversationState.AskingQuestions; }
        public void Checkout() { State = ConversationState.Checkout; }

        public static Conversation FromDatabaseModel(Guid id, Guid companyId, Guid interactionId, ConversationState state, DateTime startUp, DateTime? endUp)
        {
            var conversation = new Conversation();
            typeof(Conversation).GetProperty(nameof(Id))?.SetValue(conversation, id);
            typeof(Conversation).GetProperty(nameof(CompanyId))?.SetValue(conversation, companyId);
            typeof(Conversation).GetProperty(nameof(InteractionId))?.SetValue(conversation, interactionId);
            typeof(Conversation).GetProperty(nameof(State))?.SetValue(conversation, state);
            typeof(Conversation).GetProperty(nameof(StartUp))?.SetValue(conversation, startUp);
            typeof(Conversation).GetProperty(nameof(EndUp))?.SetValue(conversation, endUp);
            return conversation;
        }
    }
}