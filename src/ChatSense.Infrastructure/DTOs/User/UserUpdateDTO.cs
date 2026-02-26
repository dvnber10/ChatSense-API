using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ChatSense.Infrastructure.DTOs.User
{
    public class UserUpdateDTO
    {
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;

    }
}