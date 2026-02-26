using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ChatSense.Application.DTOs.Response;
using ChatSense.Application.Interfaces.IPresenter;
using ChatSense.Domain.Entities;

namespace ChatSense.Infrastructure.Presenters
{
    public class CompanyPresenter : IPresenter<Company, CompanyViewModel>
    {
        public CompanyViewModel PrepareViewModel(Company entity)
        {
            return new CompanyViewModel
            {
                Id = entity.Id,
                Name = entity.Name,
                UserId = entity.UserId,
                Description = entity.Description,
                Phone = entity.WhatsAppNumber
            };
        }
    }
}