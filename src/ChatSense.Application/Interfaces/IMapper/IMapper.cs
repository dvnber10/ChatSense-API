using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ChatSense.Application.Interfaces
{
    public interface IMapper<Dto, Entity>
    {
        Entity Mapper(Dto dto);
    }
}