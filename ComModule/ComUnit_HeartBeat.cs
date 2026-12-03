using DataSet;
using PLC;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComModule
{
    [Serializable]
    [ComUnit(1, EEndPortType.Signal, "心跳信号")]
    public class ComUnit_HeartBeat : ComUnit
    {
        public ComUnit_HeartBeat()
        {
            CurName = "心跳信号";
        }

        private AddrInfo _Address_Send;
        [Category("地址设置"), DisplayName("数据发送地址"), Description("数据发送地址，CCD->PLC")]
        public AddrInfo Address_Send
        {
            get => _Address_Send;
            set
            {
                if (_Address_Send != value)
                {
                    _Address_Send = value;
                }
            }
        }

        private int _CycleTime = 250;
        [Category("操作设置"), DisplayName("循环周期控制"), Description("设置发送心跳信号循环周期（ms）")]
        public int CycleTime
        {
            get => _CycleTime;
            set => _CycleTime = value;
        }

        private DateTime dateTime = DateTime.Now;

        public override bool Execute()
        {
            if (!Enable) return false;

            if (_Address_Send != null)
            {
                if ((DateTime.Now - dateTime).TotalMilliseconds > CycleTime)
                {
                    dateTime = DateTime.Now;
                    return EndPort.Client.Write(_Address_Send, "1");
                }
                else
                    return true;
            }

            return false;
        }
    }
}
