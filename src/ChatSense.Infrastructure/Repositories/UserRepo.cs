using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper.QueryableExtensions;
using ChatSense.Application.Interfaces.IRepo;
using ChatSense.Domain.Entities;
using ChatSense.Infrastructure.Mappers;
using ChatSense.Infrastructure.Persistence;
using ChatSense.Infrastructure.Persistence.Models;
using ChatSense.Infrastructure.Presenters;
using Microsoft.EntityFrameworkCore;

namespace ChatSense.Infrastructure.Repositories
{
    public class UserRepo : ICrudRepo<User>
    {
        private readonly ChatSenseDbContext _context;

        public UserRepo(ChatSenseDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> Create(User entity)
        {
            var insert = new UserModel
            {
                Name = entity.Name,
                Email = entity.Email,
            };

            var response = await _context.Users.AddAsync(insert);
            await _context.SaveChangesAsync();
            return insert.Id;
        }

        public async Task<bool> Delete(Guid id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user is null)
            {
                return false;
            }
            else
            {
                var response = _context.Users.Remove(user);
            }
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<User>> GetAll()
        {
            return await _context.Users.Select(x => new User
            {
                Id = x.Id,
                Name = x.Name,
                Email = x.Email,
                CreatedAt = x.CreatedAt,
                Role = x.Role,
                Status = x.Status
            }).ToListAsync();


        }

        public async Task<User> GetById(Guid id)
        {
            var response = await _context.Users.Where(p => p.Id == id).Select(
                x => new User
                {
                    Id = x.Id,
                    Name = x.Name,
                    Email = x.Email,
                    CreatedAt = x.CreatedAt,
                    Role = x.Role,
                    Status = x.Status
                }).FirstOrDefaultAsync();
            if (response is null) return new User();
            return response;

        }

        public async Task<bool> Update(Guid id, User entity)
        {
            var updateUser = new UserModel
            {
                Id = id,
                Name = entity.Name,
                Email = entity.Email,
                Role = entity.Role,
                Status = entity.Status
            };
            _context.Users.Update(updateUser);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}