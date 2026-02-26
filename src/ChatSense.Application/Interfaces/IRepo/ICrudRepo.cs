using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ChatSense.Application.Interfaces.IRepo
{
    public interface ICrudRepo<T>
    {
        Task<Guid> Create(T entity);
        Task<List<T>> GetAll();
        Task<T> GetById(Guid id);
        Task<bool> Update(Guid id, T entity);
        Task<bool> Delete(Guid id);

    }
}