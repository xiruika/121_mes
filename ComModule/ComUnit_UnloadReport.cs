using DataSet;
using Enity;
using LogModule;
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
    [ComUnit(8, EEndPortType.Signal, "设备下料")]
    public class ComUnit_UnloadReport : ComUnit
    {
        public ComUnit_UnloadReport()
        {
            CurName = "设备下料";
        }

        private AddrInfo _Address_Unload;
        [Category("地址设置"), DisplayName("下料触发地址"), Description("下料触发地址，PLC->MES")]
        public AddrInfo Address_Unload
        {
            get => _Address_Unload;
            set
            {
                if (_Address_Unload != value)
                {
                    _Address_Unload = value;
                }
            }
        }

        private AddrInfo _Address_Code;
        [Category("地址设置"), DisplayName("下料条码地址"), Description("下料条码地址，PLC->MES")]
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

        private AddrInfo _Address_Qty;
        [Category("地址设置"), DisplayName("物料余量地址"), Description("物料余量地址，PLC->MES")]
        public AddrInfo Address_Qty
        {
            get => _Address_Qty;
            set
            {
                if (_Address_Qty != value)
                {
                    _Address_Qty = value;
                }
            }
        }

        private AddrInfo _Address_FeedType;
        [Category("地址设置"), DisplayName("物料类型地址"), Description("物料类型地址，PLC->MES")]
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

        private bool _IsResetUnload = true;
        [Category("操作设置"), DisplayName("下料信号是否复位"), Description("下料触发地址在读取有信号后是否对信号进行复位")]
        public bool IsResetUnload
        {
            get => _IsResetUnload;
            set => _IsResetUnload = value;
        }

        private bool _IsSendUnloadResult = false;
        [Category("反馈设置"), DisplayName("是否发送下料结果"), Description("接收到外接设备客户端反馈的下料结果是否发送给PLC")]
        public bool IsSendUnloadResult
        {
            get => _IsSendUnloadResult;
            set => _IsSendUnloadResult = value;
        }

        private AddrInfo _Address_UnloadResult;
        [Category("反馈设置"), DisplayName("下料结果写入地址"), Description("下料结果写入地址，MES->PLC")]
        public AddrInfo Address_UnloadResult
        {
            get => _Address_UnloadResult;
            set => _Address_UnloadResult = value;
        }

        public override bool Execute()
        {
            if (!Enable) return false;

            bool ret = true;

            if (_Address_Unload != null && !string.IsNullOrEmpty(_Address_Unload.AddrLabel))
            {
                object[] value = null;
                bool flag = EndPort.Client.Read(ref value, _Address_Unload);

                if (flag && value[0] is int state)
                {
                    if (state == 1)
                    {
                        if (_IsResetUnload) flag = EndPort.Client.Write(_Address_Unload, "0");

                        object[] code = null, qty = null, feedType = null;
                        flag = EndPort.Client.Read(ref code, _Address_Code);
                        flag = EndPort.Client.Read(ref qty, _Address_Qty) && flag;
                        flag = EndPort.Client.Read(ref feedType, _Address_FeedType) && flag;

                        if (flag && code.Length > 0 && qty.Length > 0 && feedType.Length > 0)
                        {
                            EquipUnloadDataKit equipUnloadData = new EquipUnloadDataKit();
                            equipUnloadData.Time = DateTime.Now;
                            equipUnloadData.Code = code[0].ToString();
                            equipUnloadData.Qty = qty[0].ToString();
                            equipUnloadData.ScanType = (EScanType)int.Parse(feedType[0].ToString());
                            equipUnloadData.DataType = 0;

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

            if (IsSendUnloadResult)
            {
                if (_Address_UnloadResult != null && !string.IsNullOrEmpty(result))
                {
                    ret = EndPort.Client.Write(_Address_UnloadResult, result);

                    if (ret)
                    {
                        string dataInfo = $"PLC地址:{_Address_UnloadResult.AddrLabel}  发送下料结果:{result}";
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
