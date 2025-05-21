using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kvno.ProtokollApp.Shared.Helpers;
public class DateHelper
{

   
    public string SwapUSAGermanCultures(string date)
    {
        return date.Substring(3,2)+"."+ date.Substring(0, 2)+"."+ date.Substring(6, 4);
    }
}
