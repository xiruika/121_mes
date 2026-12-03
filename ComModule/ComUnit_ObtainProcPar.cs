using DataSet;
using Enity;
using LogModule;
using MesMoudle;
using MYSocket;
using PLC;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComModule
{
    [Serializable]
    [ComUnit(10, EEndPortType.Signal, "设备参数下发")]
    public class ComUnit_ObtainProcPar : ComUnit
    {
        public ComUnit_ObtainProcPar()
        {
            CurName = "设备参数下发";
        }

        private AddrInfo _Address_ObtainPar;
        [Category("地址设置"), DisplayName("参数下发地址"), Description("参数下发地址，PLC->MES")]
        public AddrInfo Address_ObtainPar
        {
            get => _Address_ObtainPar;
            set
            {
                if (_Address_ObtainPar != value)
                {
                    _Address_ObtainPar = value;
                }
            }
        }

        public override bool Write(string result, string[] data)
        {
            if (!Enable) return false;

            if (data != null && data.Length > 0)
            {
                return EndPort.Client.Write(_Address_ObtainPar, string.Join(",", data));
            }
            else
                return false;
        }
    }
}
