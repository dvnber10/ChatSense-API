using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ChatSense.Application.Interfaces.IPresenter
{
    public interface IPresenter<Entity, ViewModel>
    {
        ViewModel PrepareViewModel(Entity entity);
    }
}