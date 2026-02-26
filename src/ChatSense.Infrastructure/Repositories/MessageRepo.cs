using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ChatSense.Application.Interfaces.IRepo;
using ChatSense.Domain.Entities;
using ChatSense.Infrastructure.Persistence;
using ChatSense.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatSense.Infrastructure.Repositories
{
    /// <summary>
    /// Repositorio para la entidad Message
    /// </summary>
    public class MessageRepo : IMessageCrudRepo
    {
        private readonly ChatSenseDbContext _context;

        public MessageRepo(ChatSenseDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> Create(Message entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            var messageModel = new MessageModel
            {
                Id = entity.Id,
                ConversationId = entity.ConversationId,
                Sender = entity.Sender,
                Content = entity.Content,
                CreatedAt = entity.SentAt
            };

            await _context.Set<MessageModel>().AddAsync(messageModel);
            await _context.SaveChangesAsync();
            return entity.Id;
        }

        public async Task<List<Message>> GetAll()
        {
            return await _context.Set<MessageModel>()
                .Select(x => Message.FromDatabaseModel(
                    x.Id,
                    x.ConversationId,
                    x.Sender,
                    x.Content,
                    x.CreatedAt))
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Message> GetById(Guid id)
        {
            var messageModel = await _context.Set<MessageModel>()
                .Where(m => m.Id == id)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (messageModel == null)
                throw new KeyNotFoundException($"Message with id {id} not found");

            return Message.FromDatabaseModel(
                messageModel.Id,
                messageModel.ConversationId,
                messageModel.Sender,
                messageModel.Content,
                messageModel.CreatedAt);
        }

        public async Task<bool> Update(Guid id, Message entity)
        {
            var messageModel = await _context.Set<MessageModel>().FindAsync(id);
            if (messageModel == null)
                return false;

            messageModel.Content = entity.Content;
            _context.Set<MessageModel>().Update(messageModel);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> Delete(Guid id)
        {
            var messageModel = await _context.Set<MessageModel>().FindAsync(id);
            if (messageModel == null)
                return false;

            _context.Set<MessageModel>().Remove(messageModel);
            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Obtiene todos los mensajes de una conversación
        /// </summary>
        public async Task<List<Message>> GetByConversationId(Guid conversationId)
        {
            return await _context.Set<MessageModel>()
                .Where(m => m.ConversationId == conversationId)
                .OrderBy(m => m.CreatedAt)
                .Select(x => Message.FromDatabaseModel(
                    x.Id,
                    x.ConversationId,
                    x.Sender,
                    x.Content,
                    x.CreatedAt))
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
