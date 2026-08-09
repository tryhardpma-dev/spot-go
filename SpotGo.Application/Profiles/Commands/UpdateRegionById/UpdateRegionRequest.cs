using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpotGo.Application.Profiles.Commands.UpdateRegionById
{
    public sealed record UpdateRegionRequest(string city, string country);

}
