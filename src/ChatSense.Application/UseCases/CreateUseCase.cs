using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ChatSense.Application.Interfaces;
using ChatSense.Application.Interfaces.IPresenter;
using ChatSense.Application.Interfaces.IProcessor;
using ChatSense.Application.Interfaces.IRepo;

namespace ChatSense.Application.UseCases.User
{
    public class CreateUseCase<Entity, ViewModel, Dto>
    {
        private readonly ICrudRepo<Entity> _repository;
        private readonly IMapper<Dto, Entity> _mapper;
        private readonly IPreProcessor<Dto>? _preProcessor;

        public CreateUseCase(ICrudRepo<Entity> repository, IMapper<Dto, Entity> mapper, IPreProcessor<Dto>? preProcessor = null)
        {
            _repository = repository;
            _mapper = mapper;
            _preProcessor = preProcessor;
        }
        public async Task<Guid> Execute(Dto dto)
        {
            if (_preProcessor != null) await _preProcessor.Process(dto);
            var entity = _mapper.Mapper(dto);
            var result = await _repository.Create(entity);
            return result;
        }

    }
}