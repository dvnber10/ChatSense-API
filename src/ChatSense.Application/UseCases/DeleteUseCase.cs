using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ChatSense.Application.Interfaces.IRepo;

namespace ChatSense.Application.UseCases
{
    public class DeleteUseCase<Entity>
    {
        public ICrudRepo<Entity> _repo;

        public DeleteUseCase(ICrudRepo<Entity> repo)
        {
            _repo = repo;
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _repo.GetById(id);
            if (entity is null) return false;
            return await _repo.Delete(id);
        }

    }
}