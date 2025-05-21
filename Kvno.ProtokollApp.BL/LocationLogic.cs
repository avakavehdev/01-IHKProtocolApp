using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kvno.ProtokollApp.DL.Database;
using Kvno.ProtokollApp.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace Kvno.ProtokollApp.BL;
public class LocationLogic(Context Context) : ILocationLogic
{
    public  IEnumerable<Location> GetAllLocations()
    {
        return  Context.Locations.AsEnumerable();
    }
}
