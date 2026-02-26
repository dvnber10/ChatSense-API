using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ChatSense.Domain.Enums;

namespace ChatSense.Application.Interfaces.External
{
    public interface IDetectIntentionService
    {
        Intention Detect(string text);
    }
}