using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ChatSense.Application.Interfaces.IPresenter;
using ChatSense.Application.Interfaces.IRepo;

namespace ChatSense.Application.UseCases
{
    public class GetAllUseCase<Entity, ViewModel>
    {
        public ICrudRepo<Entity> _repo;
        public IPresenter<Entity, ViewModel> _presenter;
        public GetAllUseCase(ICrudRepo<Entity> repo, IPresenter<Entity, ViewModel> presenter)
        {
            _repo = repo;
            _presenter = presenter;
        }

        public async Task<List<ViewModel>> Execute()
        {
            var data = await _repo.GetAll();
            List<ViewModel> list = new List<ViewModel>();
            foreach (var item in data)
            {
                var Data = _presenter.PrepareViewModel(item);
                list.Add(Data);
            }
            return list;
        }

    }
}