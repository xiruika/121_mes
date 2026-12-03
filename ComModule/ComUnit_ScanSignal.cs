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
    [ComUnit(2, EEndPortType.Signal, "扫码信号")]
    public class ComUnit_ScanSignal : ComUnit
    {
        public ComUnit_ScanSignal()
        {
            CurName = "扫码信号";
        }

        private AddrInfo _Address_Acq;
        [Category("上料地址设置"), DisplayName("扫码信号地址"), Description("扫码信号地址，PLC->MES")]
        public AddrInfo Address_Acq
        {
            get => _Address_Acq;
            set
            {
                if (_Address_Acq != value)
                {
                    _Address_Acq = value;
                }
            }
        }

        private AddrInfo _Address_Unload;
        [Category("下料地址设置"), DisplayName("下料触发地址"), Description("下料触发地址，PLC->MES")]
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

        private AddrInfo _Address_UnloadCode;
        [Category("下料地址设置"), DisplayName("下料条码地址"), Description("下料条码地址，PLC->MES")]
        public AddrInfo Address_UnloadCode
        {
            get => _Address_UnloadCode;
            set
            {
                if (_Address_UnloadCode != value)
                {
                    _Address_UnloadCode = value;
                }
            }
        }

        private AddrInfo _Address_UnloadQty;
        [Category("下料地址设置"), DisplayName("下料余量地址"), Description("下料余量地址，PLC->MES")]
        public AddrInfo Address_UnloadQty
        {
            get => _Address_UnloadQty;
            set
            {
                if (_Address_UnloadQty != value)
                {
                    _Address_UnloadQty = value;
                }
            }
        }

        private bool _IsReset = true;
        [Category("操作设置"), DisplayName("信号是否复位"), Description("信号地址在读取有信号后是否对信号进行复位")]
        public bool IsReset
        {
            get => _IsReset;
            set => _IsReset = value;
        }

        private int _FoolProofTime = 5000;
        [Category("操作设置"), DisplayName("信号防呆时间"), Description("防呆时间内接收到的信号只有一次为有效信号，单位毫秒（ms）")]
        public int FoolProofTime
        {
            get => _FoolProofTime;
            set => _FoolProofTime = value;
        }

        private int _DeviceID = -1;
        [Category("命令设置"), DisplayName("外接设备编号"), Description("接收到信号需要触发的外接设备的编号")]
        public int DeviceID
        {
            get => _DeviceID;
            set => _DeviceID = value;
        }

        private EScanType _ScanType =  EScanType.None;
        [Category("命令设置"), DisplayName("扫码类型"), Description("接收的信号表示当前属于哪种物料扫码")]
        public EScanType ScanType
        {
            get => _ScanType;
            set => _ScanType = value;
        }

        private int _CodeLength = -1;
        [Category("命令设置"), DisplayName("条码最小长度"), Description("接收到条码的最小长度")]
        public int CodeLength
        {
            get => _CodeLength;
            set => _CodeLength = value;
        }

        private bool _IsSendResult = false;
        [Category("上料反馈设置"), DisplayName("是否发送上料结果"), Description("接收到外接设备客户端反馈的上料结果是否发送给PLC")]
        public bool IsSendResult
        {
            get => _IsSendResult;
            set => _IsSendResult = value;
        }

        private AddrInfo _Address_Result;
        [Category("上料反馈设置"), DisplayName("上料结果写入地址"), Description("上料结果写入地址，MES->PLC")]
        public AddrInfo Address_Result
        {
            get => _Address_Result;
            set => _Address_Result = value;
        }

        private bool _IsSendData = false;
        [Category("上料反馈设置"), DisplayName("是否发送上料条码"), Description("接收到外接设备客户端反馈的条码是否发送给PLC")]
        public bool IsSendData
        {
            get => _IsSendData;
            set => _IsSendData = value;
        }

        private AddrInfo _Address_Data;
        [Category("上料反馈设置"), DisplayName("上料条码写入地址"), Description("上料条码写入地址，MES->PLC")]
        public AddrInfo Address_Data
        {
            get => _Address_Data;
            set => _Address_Data = value;
        }

        private bool _IsSendQty = false;
        [Category("上料反馈设置"), DisplayName("是否发送物料余量"), Description("接收到物料余量是否发送给PLC")]
        public bool IsSendQty
        {
            get => _IsSendQty;
            set => _IsSendQty = value;
        }

        private AddrInfo _Address_Qty;
        [Category("上料反馈设置"), DisplayName("物料余量写入地址"), Description("物料余量写入地址，PLC->MES")]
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

        private bool _IsSendUnloadResult = false;
        [Category("下料反馈设置"), DisplayName("是否发送下料结果"), Description("接收到外接设备客户端反馈的下料结果是否发送给PLC")]
        public bool IsSendUnloadResult
        {
            get => _IsSendUnloadResult;
            set => _IsSendUnloadResult = value;
        }

        private AddrInfo _Address_UnloadResult;
        [Category("下料反馈设置"), DisplayName("下料结果写入地址"), Description("下料结果写入地址，MES->PLC")]
        public AddrInfo Address_UnloadResult
        {
            get => _Address_UnloadResult;
            set => _Address_UnloadResult = value;
        }

        private DateTime dateTime = DateTime.Now;

        public override bool Execute()
        {
            if (!Enable) return false;

            bool ret = true;

            if (_Address_Acq != null && !string.IsNullOrEmpty(_Address_Acq.AddrLabel))
            {
                object[] value = null;
                bool flag = EndPort.Client.Read(ref value, _Address_Acq);
                if (flag && value[0] is int state)
                {
                    if (state == 1)
                    {
                        if (_IsReset) flag = EndPort.Client.Write(_Address_Acq, "0");

                        if ((DateTime.Now - dateTime).TotalMilliseconds > _FoolProofTime)
                        {
                            dateTime = DateTime.Now;

                            ScanSignalDataKit scanSignalData = new ScanSignalDataKit();
                            scanSignalData.Time = dateTime;
                            scanSignalData.ValidFlag = true;
                            scanSignalData.DeviceID = _DeviceID;
                            scanSignalData.ScanType = _ScanType;

                            string dataInfo = $"PLC地址:{_Address_Acq.AddrLabel} 设备ID:{_DeviceID} 扫码类型:{Enum.GetName(typeof(EScanType), _ScanType)}";
                            TransferLogDataKit infoData = new TransferLogDataKit("PLC->MES", dataInfo);
                            ALogHelper.ReceiveLogData(infoData);
                            Logger.Data.ReceiveTransferData(infoData);

                            EndPort.ReceiveScanSignal(scanSignalData);
                        }
                    }

                    ret = flag;
                }
            }

            if (_Address_Unload != null && !string.IsNullOrEmpty(_Address_Unload.AddrLabel))
            {
                object[] value = null;
                bool flag = EndPort.Client.Read(ref value, _Address_Unload);

                if (flag && value[0] is int state)
                {
                    if (state == 1)
                    {
                        if (_IsReset) flag = EndPort.Client.Write(_Address_Unload, "0");

                        string dataInfo = $"PLC地址:{_Address_Unload.AddrLabel} 下料类型:{Enum.GetName(typeof(EScanType), _ScanType)}";
                        TransferLogDataKit infoData = new TransferLogDataKit("PLC->MES", dataInfo);
                        ALogHelper.ReceiveLogData(infoData);
                        Logger.Data.ReceiveTransferData(infoData);

                        object[] code = null, qty = null;
                        flag = EndPort.Client.Read(ref code, _Address_UnloadCode);
                        flag = EndPort.Client.Read(ref qty, _Address_UnloadQty) && flag;

                        if (flag && code.Length > 0 && qty.Length > 0)
                        {
                            dataInfo = $"物料条码:{code[0].ToString()} 物料余量:{qty[0].ToString()}";
                            infoData = new TransferLogDataKit("PLC->MES", dataInfo);
                            ALogHelper.ReceiveLogData(infoData);
                            Logger.Data.ReceiveTransferData(infoData);

                            EquipUnloadDataKit equipUnloadData = new EquipUnloadDataKit();
                            equipUnloadData.Time = DateTime.Now;
                            equipUnloadData.Code = code[0].ToString();
                            equipUnloadData.Qty = (double.Parse(qty[0].ToString()) / 100.0).ToString();
                            equipUnloadData.ScanType = _ScanType;
                            equipUnloadData.DataType = 0;

                            EndPort.ReceiveUnloadSignal(equipUnloadData);
                        }
                    }

                    ret = flag && ret;
                }
            }

            return ret;
        }

        public override bool Write(string result, string[] data)
        {
            if (!Enable) return false;

            bool ret = true;

            if (data != null)
            {
                if (IsSendData && !string.IsNullOrEmpty(result) && result == "1")
                {
                    if (_Address_Data != null && data != null && data.Length >= 2)
                    {
                        ret = EndPort.Client.Write(_Address_Data, data[0]);

                        if (ret)
                        {
                            string dataInfo = $"PLC地址:{_Address_Data.AddrLabel}  发送条码:{data[0]}";
                            TransferLogDataKit infoData = new TransferLogDataKit("MES->PLC", dataInfo);
                            ALogHelper.ReceiveLogData(infoData);
                            Logger.Data.ReceiveTransferData(infoData);
                        }
                        else
                        {
                            string dataInfo = $"PLC地址:{_Address_Data.AddrLabel} 发送条码失败！";
                            TransferLogDataKit infoData = new TransferLogDataKit("MES->PLC", dataInfo);
                            ALogHelper.ReceiveLogData(infoData);
                            Logger.Data.ReceiveTransferData(infoData);
                        }
                    }
                    else
                        ret = false;
                }

                if (IsSendQty && ret && !string.IsNullOrEmpty(result) && result == "1")
                {
                    if (_Address_Qty != null && data != null && data.Length >= 2)
                    {
                        ret = EndPort.Client.Write(_Address_Qty, data[1]);

                        if (ret)
                        {
                            string dataInfo = $"PLC地址:{_Address_Qty.AddrLabel}  发送余量:{data[1]}";
                            TransferLogDataKit infoData = new TransferLogDataKit("MES->PLC", dataInfo);
                            ALogHelper.ReceiveLogData(infoData);
                            Logger.Data.ReceiveTransferData(infoData);
                        }
                        else
                        {
                            string dataInfo = $"PLC地址:{_Address_Qty.AddrLabel} 发送余量失败！";
                            TransferLogDataKit infoData = new TransferLogDataKit("MES->PLC", dataInfo);
                            ALogHelper.ReceiveLogData(infoData);
                            Logger.Data.ReceiveTransferData(infoData);
                        }
                    }
                    else
                        ret = false;
                }

                if (IsSendResult && ret)
                {
                    if (_Address_Result != null && !string.IsNullOrEmpty(result))
                    {
                        ret = EndPort.Client.Write(_Address_Result, result);

                        if (ret)
                        {
                            string dataInfo = $"PLC地址:{_Address_Result.AddrLabel}  发送上料结果:{result}";
                            TransferLogDataKit infoData = new TransferLogDataKit("MES->PLC", dataInfo);
                            ALogHelper.ReceiveLogData(infoData);
                            Logger.Data.ReceiveTransferData(infoData);
                        }
                        else
                        {
                            string dataInfo = $"PLC地址:{_Address_Result.AddrLabel} 发送上料结果失败！";
                            TransferLogDataKit infoData = new TransferLogDataKit("MES->PLC", dataInfo);
                            ALogHelper.ReceiveLogData(infoData);
                            Logger.Data.ReceiveTransferData(infoData);
                        }
                    }
                    else
                        ret = false;
                }
            }
            else
            {
                if (_IsSendUnloadResult)
                {
                    if (_Address_UnloadResult != null && !string.IsNullOrEmpty(_Address_UnloadResult.AddrLabel) && !string.IsNullOrEmpty(result))
                    {
                        ret = EndPort.Client.Write(_Address_UnloadResult, result);

                        if (ret)
                        {
                            string dataInfo = $"PLC地址:{_Address_UnloadResult.AddrLabel}  发送{Enum.GetName(typeof(EScanType), _ScanType)}下料结果:{result}";
                            TransferLogDataKit infoData = new TransferLogDataKit("MES->PLC", dataInfo);
                            ALogHelper.ReceiveLogData(infoData);
                            Logger.Data.ReceiveTransferData(infoData);
                        }
                    }
                    else
                        ret = false;
                }
            }

            return ret;
        }
    }
}
