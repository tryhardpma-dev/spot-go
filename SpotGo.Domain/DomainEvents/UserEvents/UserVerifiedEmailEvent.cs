using SpotGo.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpotGo.Domain.DomainEvents.UserEvents
{
    public sealed record UserVerifiedEmailEvent(Guid Id) : IDomainEvent
    {
    }
}
