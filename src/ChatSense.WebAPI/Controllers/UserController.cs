using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ChatSense.Application.UseCases;
using ChatSense.Application.UseCases.User;
using ChatSense.Domain.Entities;
using ChatSense.Infrastructure.DTOs.User;
using ChatSense.Infrastructure.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace ChatSense.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly CreateUseCase<User, UserViewModel, UserCreateDTO> createUseCase;
        private readonly GetUseCase<User, UserViewModel> getUserUseCase;
        private readonly UpdateUseCase<User, UserUpdateDTO> updateUseCase;
        private readonly DeleteUseCase<User> deleteUseCase;
        private readonly GetAllUseCase<User, UserViewModel> getAllUseCase;

        public UserController(
            CreateUseCase<User, UserViewModel, UserCreateDTO> createUseCase,
            GetUseCase<User, UserViewModel> getUserUseCase,
            UpdateUseCase<User, UserUpdateDTO> userUpdate,
            DeleteUseCase<User> deleteUseCase,
            GetAllUseCase<User, UserViewModel> getAllUseCase
            )
        {
            this.updateUseCase = userUpdate;
            this.getUserUseCase = getUserUseCase;
            this.createUseCase = createUseCase;
            this.deleteUseCase = deleteUseCase;
            this.getAllUseCase = getAllUseCase;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] UserCreateDTO dto)
        {
            var result = await createUseCase.Execute(dto);
            return Ok(result);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {

            var result = await getUserUseCase.ExecuteAsync(id);
            return Ok(result);
        }
        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UserUpdateDTO dto)
        {
            var result = await updateUseCase.Execute(dto, id);
            return Ok(result);
        }
        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await deleteUseCase.DeleteAsync(id);
            if (!result) return StatusCode(StatusCodes.Status404NotFound, "Usuario No encontrado");
            return StatusCode(StatusCodes.Status202Accepted, "Usuario eliminado caorrectamente");
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await getAllUseCase.Execute();
            return Ok(result);
        }
    }
}