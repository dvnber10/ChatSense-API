using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ChatSense.Domain.Enums;

namespace ChatSense.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public RoleType Role { get; set; }
        public UserStatus Status { get; set; }

        public User()
        {

        }
        public User(string name, string email, RoleType role)
        {
            Id = Guid.NewGuid();
            Name = name;
            Email = email;
            Role = role;
            Status = UserStatus.Inactivo;
            CreatedAt = DateTime.UtcNow;
        }
        // Verificaciones de rol
        public bool IsAdmin() => Role == RoleType.Administrador;
        public bool IsCompany() => Role == RoleType.Empresa;
        public bool IsCustomer() => Role == RoleType.Cliente;
        // 1 - Activo, 2 - Inactivo, 3 - Suspendido
        public void Activate() => Status = UserStatus.Activo;
        public void Deactivate() => Status = UserStatus.Inactivo;
        public void Suspend() => Status = UserStatus.Suspendido;
    }
}