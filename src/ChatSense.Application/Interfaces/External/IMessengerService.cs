using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ChatSense.Application.Interfaces.External
{
    public interface IMessengerService
    {
        Task<string> SendMessage(string psid, string message, string accessToken);

    }
}