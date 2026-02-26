using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ChatSense.Application.Interfaces;
using ChatSense.Domain.Entities;
using ChatSense.Infrastructure.DTOs.Company;

namespace ChatSense.Infrastructure.Mappers
{
    public class CompanyUpdateMapper : IMapper<CompanyUpdateDTO, Company>
    {
        public Company Mapper(CompanyUpdateDTO dto)
        {
            return new Company()
            {
                Name = dto.Name,
                Description = dto.Description,
                WhatsAppNumber = dto.Phone,
                WhatsAppPhoneNumberId = dto.WhatsAppPhoneNumberId
            };
        }
    }
}