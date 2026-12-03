using DataSet;
using Enity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComModule
{
    public class ComModule_General
    {
        public string CurName;

        public List<EndPort> EndPort;

        public ComModule_General(string moduleName)
        {
            CurName = moduleName;
            EndPort = new List<EndPort>();
        }

        public void RegisterEndPort(EndPort port)
        {
            if (port == null)
            {
                OnAlarmCallback(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO | AlarmInfoDataKit.MSG_TYPE_SHOW,
                                AlarmInfoDataKit.MSG_LEVEL_ALARM,
                                "端口不能为null",
                                CurName);

                return;
            }

            if (EndPort.Contains(port))
            {
                OnAlarmCallback(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO | AlarmInfoDataKit.MSG_TYPE_SHOW,
                                AlarmInfoDataKit.MSG_LEVEL_ALARM,
                                "此端口已被添加",
                                CurName);

                return;
            }

            EndPort.Add(port);
        }

        public EndPort RegisterEndPort(EEndPortType portType, string portName)
        {
            EndPort port = ComFactory.CreateEndPort(portType, portName);
            EndPort.Add(port);

            return port;
        }

        protected void OnAlarmCallback(int type, int level, string describe, string source)
        {
            ALogHelper.ReceiveLogData(type, level, describe, source);
        }

    }
}
