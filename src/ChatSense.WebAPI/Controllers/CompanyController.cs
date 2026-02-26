using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ChatSense.Application.DTOs.Response;
using ChatSense.Application.UseCases;
using ChatSense.Application.UseCases.User;
using ChatSense.Domain.Entities;
using ChatSense.Infrastructure.DTOs.Company;
using Microsoft.AspNetCore.Mvc;

namespace ChatSense.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CompanyController : ControllerBase
    {
        private readonly CreateUseCase<Company, CompanyViewModel, CompanyCreateDTO> _createCompanyUseCase;
        private readonly GetUseCase<Company, CompanyViewModel> _getCompanyByIdUseCase;
        private readonly GetAllUseCase<Company, CompanyViewModel> _getAllCompanyUseCase;
        private readonly UpdateUseCase<Company, CompanyUpdateDTO> _updateCompanyUseCase;
        private readonly DeleteUseCase<Company> _deleteCompanyUseCase;
        public CompanyController(
            CreateUseCase<Company, CompanyViewModel, CompanyCreateDTO> createCompanyUseCase, GetUseCase<Company, CompanyViewModel> getCompanyUseCase,
            GetAllUseCase<Company, CompanyViewModel> getAllCompanyUseCase,
            UpdateUseCase<Company, CompanyUpdateDTO> updateCompanyUseCase,
            DeleteUseCase<Company> deleteCompanyUseCase
            )
        {
            _createCompanyUseCase = createCompanyUseCase;
            _getCompanyByIdUseCase = getCompanyUseCase;
            _getAllCompanyUseCase = getAllCompanyUseCase;
            _deleteCompanyUseCase = deleteCompanyUseCase;
            _updateCompanyUseCase = updateCompanyUseCase;
        }
        [HttpPost]
        public async Task<IActionResult> CreateCompany([FromBody] CompanyCreateDTO company)
        {
            var result = await _createCompanyUseCase.Execute(company);
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCompanyById(Guid id)
        {
            var result = await _getCompanyByIdUseCase.ExecuteAsync(id);
            return Ok(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetAllCompanies()
        {
            var result = await _getAllCompanyUseCase.Execute();
            return Ok(result);
        }
        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateCompany(Guid id, [FromBody] CompanyUpdateDTO company)
        {
            var result = await _updateCompanyUseCase.Execute(company, id);
            return Ok(result);
        }
        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteCompany(Guid id)
        {
            await _deleteCompanyUseCase.DeleteAsync(id);
            return NoContent();
        }
    }
}