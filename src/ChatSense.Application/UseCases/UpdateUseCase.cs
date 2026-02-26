using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ChatSense.Application.Interfaces;
using ChatSense.Application.Interfaces.IPresenter;
using ChatSense.Application.Interfaces.IRepo;

namespace ChatSense.Application.UseCases.User
{
    public class UpdateUseCase<Entity, Dto>
    {
        private readonly ICrudRepo<Entity> _repo;
        private readonly IMapper<Dto, Entity> _mapper;

        public UpdateUseCase(ICrudRepo<Entity> repo, IMapper<Dto, Entity> mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        public async Task<bool> Execute(Dto dto, Guid id)
        {
            var entity = _mapper.Mapper(dto);
            var result = await _repo.Update(id, entity);
            return result;
        }

    }
}