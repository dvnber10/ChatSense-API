using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ChatSense.Application.Interfaces.IProcessor
{
    public interface IPreProcessor<Dto>
    {
        Task<Dto> Process(Dto request);

    }
}