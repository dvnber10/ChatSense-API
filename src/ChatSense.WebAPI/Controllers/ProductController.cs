using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ChatSense.Application.DTOs.Response;
using ChatSense.Application.UseCases.User;
using ChatSense.Domain.Entities;
using ChatSense.Infrastructure.DTOs.Product;
using ChatSense.WebAPI.Request;
using Microsoft.AspNetCore.Mvc;

namespace ChatSense.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly CreateUseCase<Entity, ProductViewModel, ProductCreateDTO> _createUseCase;
        public ProductController(CreateUseCase<Entity, ProductViewModel, ProductCreateDTO> createUseCase)
        {
            _createUseCase = createUseCase;
        }
        [HttpPost]
        public async Task<IActionResult> Post([FromForm] ProductRequest product)
        {
            var stream = product.Image.OpenReadStream();
            var dto = new ProductCreateDTO
            {
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                CompanyId = product.CompanyId,
                Stock = product.Stock,
                Image = stream,
            };
            var result = await _createUseCase.Execute(dto);
            return Ok(result);
        }
    }
}