using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml;
using ChatSense.Application.Interfaces;
using ChatSense.Domain.Entities;
using ChatSense.Infrastructure.DTOs.User;
using ChatSense.Infrastructure.Persistence.Models;

namespace ChatSense.Infrastructure.Mappers
{
    public class UserMapper : IMapper<UserCreateDTO, User>
    {
        public User Mapper(UserCreateDTO dto)
        {
            return new User(dto.Name, dto.Email, dto.Role);
        }
    }
}