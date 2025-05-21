using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kvno.ProtokollApp.DL.Database;
using Kvno.ProtokollApp.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace Kvno.ProtokollApp.BL;
public class ParticipantLogic : IParticipantLogic
{
    private Context _context;
    public ParticipantLogic(Context context)
    {
        _context = context;
    }

    public  IEnumerable<Participant> GetParticipants()
    {
        return _context.Participants.AsEnumerable();
    }
}

