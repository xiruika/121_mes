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
    [ComUnit(9, EEndPortType.Signal, "零部件下机")]
    public class ComUnit_CompRemoval : ComUnit
    {
        public ComUnit_CompRemoval()
        {
            CurName = "零部件下机";
        }

        private AddrInfo _Address_Removal;
        [Category("地址设置"), DisplayName("下机触发地址"), Description("下机触发地址，PLC->MES")]
        public AddrInfo Address_Removal
        {
            get => _Address_Removal;
            set
            {
                if (_Address_Removal != value)
                {
                    _Address_Removal = value;
                }
            }
        }

        private AddrInfo _Address_Code;
        [Category("地址设置"), DisplayName("下机条码地址"), Description("下机条码地址，PLC->MES")]
        public AddrInfo Address_Code
        {
            get => _Address_Code;
            set
            {
                if (_Address_Code != value)
                {
                    _Address_Code = value;
                }
            }
        }

        private AddrInfo _Address_State;
        [Category("地址设置"), DisplayName("零部件状态地址"), Description("零部件状态地址，PLC->MES")]
        public AddrInfo Address_State
        {
            get => _Address_State;
            set
            {
                if (_Address_State != value)
                {
                    _Address_State = value;
                }
            }
        }

        private AddrInfo _Address_FeedType;
        [Category("地址设置"), DisplayName("零部件类型地址"), Description("零部件类型地址，PLC->MES")]
        public AddrInfo Address_FeedType
        {
            get => _Address_FeedType;
            set
            {
                if (_Address_FeedType != value)
                {
                    _Address_FeedType = value;
                }
            }
        }

        private bool _IsResetRemoval = true;
        [Category("操作设置"), DisplayName("下机信号是否复位"), Description("下机触发地址在读取有信号后是否对信号进行复位")]
        public bool IsResetRemoval
        {
            get => _IsResetRemoval;
            set => _IsResetRemoval = value;
        }

        private bool _IsSendRemovalResult = false;
        [Category("反馈设置"), DisplayName("是否发送下机结果"), Description("零部件下机结果是否发送给PLC")]
        public bool IsSendRemovalResult
        {
            get => _IsSendRemovalResult;
            set => _IsSendRemovalResult = value;
        }

        private AddrInfo _Address_RemovalResult;
        [Category("反馈设置"), DisplayName("下机结果写入地址"), Description("下机结果写入地址，MES->PLC")]
        public AddrInfo Address_RemovalResult
        {
            get => _Address_RemovalResult;
            set => _Address_RemovalResult = value;
        }

        public override bool Execute()
        {
            if (!Enable) return false;

            bool ret = true;

            if (_Address_Removal != null && !string.IsNullOrEmpty(_Address_Removal.AddrLabel))
            {
                object[] value = null;
                bool flag = EndPort.Client.Read(ref value, _Address_Removal);

                if (flag && value[0] is int state)
                {
                    if (state == 1)
                    {
                        if (_IsResetRemoval) flag = EndPort.Client.Write(_Address_Removal, "0");

                        object[] code = null, compstate = null, feedType = null;
                        flag = EndPort.Client.Read(ref code, _Address_Code);
                        flag = EndPort.Client.Read(ref compstate, _Address_State) && flag;
                        flag = EndPort.Client.Read(ref feedType, _Address_FeedType) && flag;

                        if (flag && code.Length > 0 && compstate.Length > 0 && feedType.Length > 0)
                        {
                            EquipUnloadDataKit equipUnloadData = new EquipUnloadDataKit();
                            equipUnloadData.Time = DateTime.Now;
                            equipUnloadData.Code = code[0].ToString();
                            equipUnloadData.Qty = compstate[0].ToString();
                            equipUnloadData.ScanType = (EScanType)int.Parse(feedType[0].ToString());
                            equipUnloadData.DataType = 1;

                            EndPort.ReceiveUnloadSignal(equipUnloadData);
                        }
                    }

                    ret = flag;
                }
            }

            return ret;
        }

        public override bool Write(string result, string[] data)
        {
            if (!Enable) return false;

            bool ret = true;

            if (IsSendRemovalResult)
            {
                if (_Address_RemovalResult != null && !string.IsNullOrEmpty(result))
                {
                    ret = EndPort.Client.Write(_Address_RemovalResult, result);

                    if (ret)
                    {
                        string dataInfo = $"PLC地址:{_Address_RemovalResult.AddrLabel}  发送零部件下机结果:{result}";
                        TransferLogDataKit infoData = new TransferLogDataKit("MES->PLC", dataInfo);
                        ALogHelper.ReceiveLogData(infoData);
                        Logger.Data.ReceiveTransferData(infoData);
                    }
                }
                else
                    ret = false;
            }

            return ret;
        }
    }
}
