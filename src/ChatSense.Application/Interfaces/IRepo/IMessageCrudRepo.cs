using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ChatSense.Domain.Entities;

namespace ChatSense.Application.Interfaces.IRepo
{
    /// <summary>
    /// Interfaz extendida para repositorio de mensajes con búsqueda especializada
    /// </summary>
    public interface IMessageCrudRepo : ICrudRepo<Message>
    {
        /// <summary>
        /// Obtiene todos los mensajes de una conversación
        /// </summary>
        Task<List<Message>> GetByConversationId(Guid conversationId);
    }
}
