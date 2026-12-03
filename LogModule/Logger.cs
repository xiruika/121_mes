using DataSet;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace LogModule
{
    public static class Logger
    {
        public static readonly Logger_Data Log = new Logger_Data(false);
        public static readonly Logger_Data Data = new Logger_Data();
    }
}
