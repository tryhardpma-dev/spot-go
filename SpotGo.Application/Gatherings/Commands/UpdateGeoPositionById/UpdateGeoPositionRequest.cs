using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpotGo.Application.Gatherings.Commands.UpdateGeoPositionById
{
    public sealed record UpdateGeoPositionRequest(double latitude, double longitude);
   
}
