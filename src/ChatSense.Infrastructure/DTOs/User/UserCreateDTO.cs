using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ChatSense.Domain.Entities;
using ChatSense.Domain.Enums;

namespace ChatSense.Infrastructure.DTOs.User
{
    public class UserCreateDTO
    {
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public RoleType Role { get; set; }
    }
}