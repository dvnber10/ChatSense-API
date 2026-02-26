using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ChatSense.Application.Interfaces.IRepo;
using ChatSense.Domain.Entities;
using ChatSense.Infrastructure.Persistence;
using ChatSense.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace ChatSense.Infrastructure.Repositories
{
    public class CompanyRepo : ICrudRepo<Company>
    {
        private readonly ChatSenseDbContext _context;
        public CompanyRepo(ChatSenseDbContext context)
        {
            _context = context;
        }
        public async Task<Guid> Create(Company entity)
        {
            var insert = new CompanyModel
            {
                UserId = entity.UserId,
                Name = entity.Name,
                Description = entity.Description,
                WhatsappNumber = entity.WhatsAppNumber,
                WhatsAppPhoneNumberId = entity.WhatsAppPhoneNumberId,
            };
            var result = _context.Companies.AddAsync(insert);
            await _context.SaveChangesAsync();
            return insert.Id;
        }

        public async Task<bool> Delete(Guid id)
        {
            var company = await _context.Companies.FindAsync(id);
            if (company is null) return false;
            _context.Companies.Remove(company);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Company>> GetAll()
        {
            var data = await _context.Companies.Select(
                x => new Company
                {
                    Id = x.Id,
                    UserId = x.UserId,
                    Name = x.Name,
                    Description = x.Description,
                    WhatsAppNumber = x.WhatsappNumber,
                    WhatsAppPhoneNumberId = x.WhatsAppPhoneNumberId
                }
            ).ToListAsync();
            return data;
        }

        public async Task<Company> GetById(Guid id)
        {
            var result = await _context.Companies.Where(x => x.Id == id).Select(
                x => new Company
                {
                    Id = x.Id,
                    UserId = x.UserId,
                    Name = x.Name,
                    Description = x.Description,
                    WhatsAppNumber = x.WhatsappNumber
                }
            ).FirstOrDefaultAsync();
            if (result is null) return new Company();
            return result;
        }

        public async Task<bool> Update(Guid id, Company entity)
        {
            var company = await _context.Companies.FindAsync(id);
            if (company is null) return false;
            company.Name = entity.Name;
            company.Description = entity.Description;
            company.WhatsappNumber = entity.WhatsAppNumber;
            var result = _context.Companies.Update(company);
            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Obtiene una empresa por su ID de número de WhatsApp de Meta
        /// </summary>
        public async Task<Company> GetByWhatsAppPhoneNumberId(string phoneNumberId)
        {
            var result = await _context.Companies
                .Where(x => x.WhatsAppPhoneNumberId == phoneNumberId)
                .Select(x => new Company
                {
                    Id = x.Id,
                    UserId = x.UserId,
                    Name = x.Name,
                    Description = x.Description,
                    WhatsAppNumber = x.WhatsappNumber,
                    WhatsAppPhoneNumberId = x.WhatsAppPhoneNumberId,
                    PageAccessToken = x.PageAccessToken
                })
                .FirstOrDefaultAsync();

            return result ?? new Company();
        }
    }
}