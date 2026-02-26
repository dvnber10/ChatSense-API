using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ChatSense.Domain.Entities;

namespace ChatSense.Domain.Interfaces
{
    public interface IUserRepo
    {
        Task AddAsync(User user);
        Task<User> GetByIdAsync(int id);
    }
}