using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpotGo.Domain.Gatherings
{
    public class GatheringMember
    {
        public Guid UserId { get; private set; }
        protected GatheringMember() { }

        public GatheringMember(Guid userId)
        {
            UserId = userId;
        }
    }
}
