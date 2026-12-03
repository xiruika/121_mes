using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataSet
{
    public delegate void GeneralEventHandler(object sender, GeneralEventArgs e);

    public class GeneralEventArgs : EventArgs
    {
        public int MOrder;
        public int TOrder;
        public object Data;

        public GeneralEventArgs(int moduleOrder, int toolOrder, object data)
        {
            MOrder = moduleOrder;
            TOrder = toolOrder;
            Data = data;
        }
    }
}
