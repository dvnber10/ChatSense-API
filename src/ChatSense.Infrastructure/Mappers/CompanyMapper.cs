using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using ChatSense.Application.Interfaces;
using ChatSense.Domain.Entities;
using ChatSense.Infrastructure.DTOs.Company;

namespace ChatSense.Infrastructure.Mappers
{
    public class CompanyMapper : IMapper<CompanyCreateDTO, Company>
    {
        public Company Mapper(CompanyCreateDTO dto)
        {
            var company = new Company(dto.Name, dto.Description, dto.Phone, dto.UserId, dto.WhatsAppPhoneNumberId, dto.AccessToken);

            return company;
        }
    }
}