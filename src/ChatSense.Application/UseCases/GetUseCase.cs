using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ChatSense.Application.Interfaces;
using ChatSense.Application.Interfaces.IPresenter;
using ChatSense.Application.Interfaces.IRepo;

namespace ChatSense.Application.UseCases.User
{
    public class GetUseCase<Entity, ViewModel>
    {
        private readonly ICrudRepo<Entity> _repo;
        private readonly IPresenter<Entity, ViewModel> _presenter;
        public GetUseCase(ICrudRepo<Entity> repo, IPresenter<Entity, ViewModel> presenter)
        {
            _repo = repo;
            _presenter = presenter;
        }
        public async Task<ViewModel> ExecuteAsync(Guid id)
        {
            var entity = await _repo.GetById(id);
            return _presenter.PrepareViewModel(entity);
        }
    }
}