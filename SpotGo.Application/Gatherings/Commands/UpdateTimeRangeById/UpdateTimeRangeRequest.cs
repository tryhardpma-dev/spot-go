using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpotGo.Application.Gatherings.Commands.UpdateTimeRangeById
{
    public sealed record UpdateTimeRangeRequest(DateTime start, DateTime end);

}
