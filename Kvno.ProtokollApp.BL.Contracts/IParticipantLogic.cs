using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kvno.ProtokollApp.BL.Contracts;
public interface IParticipantLogic
{
    IEnumerable<Participant> GetParticipants();
}
