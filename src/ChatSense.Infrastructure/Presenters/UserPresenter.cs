using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ChatSense.Application.Interfaces.IPresenter;
using ChatSense.Domain.Entities;
using ChatSense.Infrastructure.Persistence.Models;
using ChatSense.Infrastructure.ViewModel;

namespace ChatSense.Infrastructure.Presenters
{
    public class UserPresenter : IPresenter<User, UserViewModel>
    {
        public UserViewModel PrepareViewModel(User entity)
        {
            return new UserViewModel()
            {
                Id = entity.Id,
                Name = entity.Name,
                Email = entity.Email,
                Role = entity.Role.ToString()
            };
        }
    }
}