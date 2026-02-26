using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ChatSense.Application.Interfaces;
using ChatSense.Domain.Entities;
using ChatSense.Infrastructure.DTOs.User;

namespace ChatSense.Infrastructure.Mappers
{
    public class UserUpdateMapper : IMapper<UserUpdateDTO, User>
    {
        public User Mapper(UserUpdateDTO dto)
        {
            return new User
            {
                Name = dto.Name,
                Email = dto.Email,
            };
        }
    }
}