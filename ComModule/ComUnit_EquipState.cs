using DataSet;
using Enity;
using LogModule;
using MesMoudle;
using MYSocket;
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
    [ComUnit(4, EEndPortType.Mes, "设备状态读取")]
    public class ComUnit_EquipState : ComUnit
    {
        public ComUnit_EquipState()
        {
            CurName = "设备状态读取";
        }

        private AddrInfo _Addr_EquipState;
        [Category("地址设置"), DisplayName("设备状态地址"), Description("设备状态地址，PLC->CCD")]
        public AddrInfo Addr_EquipState
        {
            get => _Addr_EquipState;
            set
            {
                if (_Addr_EquipState != value)
                {
                    _Addr_EquipState = value;
                }
            }
        }

        public override bool Execute()
        {
            if (!Enable) return false;

            if (_Addr_EquipState != null)
            {
                object[] data = new object[0];
                bool ret = EndPort.Client.Read(ref data, _Addr_EquipState);

                if (ret && data.Length > 0)
                {
                    if (data[0] is int state)
                    {
                        if (MesParam.Instance.EquipState != state)
                        {
                            MesParam.Instance.EquipState = state;

                            string dataInfo = $"PLC地址:{_Addr_EquipState.AddrLabel} 设备状态:{state}";
                            TransferLogDataKit infoData = new TransferLogDataKit("PLC->MES", dataInfo);
                            ALogHelper.ReceiveLogData(infoData);
                        }

                        return true;
                    }
                }
                else
                    return false;
            }

            return false;
        }
    }
}
