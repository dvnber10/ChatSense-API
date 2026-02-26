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
    /// Repositorio para la entidad Conversation
    /// </summary>
    public class ConversationRepo : ICrudRepo<Conversation>
    {
        private readonly ChatSenseDbContext _context;

        public ConversationRepo(ChatSenseDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> Create(Conversation entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            var conversationModel = new ConversationModel
            {
                Id = entity.Id,
                UserId = (entity.UserId == Guid.Empty) ? null : entity.UserId, // Se actualizará después si es necesario
                State = entity.State,
                type = Domain.Enums.ChannelType.Web,
                StartUp = entity.StartUp,
                EndUp = entity.EndUp,
                CompanyId = entity.CompanyId
            };

            await _context.Conversations.AddAsync(conversationModel);
            await _context.SaveChangesAsync();
            return entity.Id;
        }

        public async Task<List<Conversation>> GetAll()
        {
            return await _context.Conversations
                .Select(x => Conversation.FromDatabaseModel(
                    x.Id,
                    Guid.Empty,
                    x.Id,
                    x.State,
                    x.StartUp,
                    x.EndUp))
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Conversation> GetById(Guid id)
        {
            var conversationModel = await _context.Conversations
                .Where(c => c.Id == id)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (conversationModel == null)
                throw new KeyNotFoundException($"Conversation with id {id} not found");

            return Conversation.FromDatabaseModel(
                conversationModel.Id,
                conversationModel.CompanyId,
                conversationModel.Id,
                conversationModel.State,
                conversationModel.StartUp,
                conversationModel.EndUp);
        }

        public async Task<bool> Update(Guid id, Conversation entity)
        {
            var conversationModel = await _context.Conversations.FindAsync(id);
            if (conversationModel == null)
                return false;

            conversationModel.State = entity.State;
            conversationModel.EndUp = entity.EndUp;

            _context.Conversations.Update(conversationModel);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> Delete(Guid id)
        {
            var conversationModel = await _context.Conversations.FindAsync(id);
            if (conversationModel == null)
                return false;

            _context.Conversations.Remove(conversationModel);
            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Obtiene todas las conversaciones de un usuario
        /// </summary>
        public async Task<List<Conversation>> GetByUserId(Guid userId)
        {
            return await _context.Conversations
                .Where(c => c.UserId == userId)
                .Select(x => Conversation.FromDatabaseModel(
                    x.Id,
                    Guid.Empty,
                    x.Id,
                    x.State,
                    x.StartUp,
                    x.EndUp))
                .AsNoTracking()
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene todas las conversaciones de una compañía
        /// </summary>
        public async Task<List<Conversation>> GetByCompanyId(Guid companyId)
        {
            return await _context.Conversations
                .Select(x => Conversation.FromDatabaseModel(
                    x.Id,
                    companyId,
                    x.Id,
                    x.State,
                    x.StartUp,
                    x.EndUp))
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
