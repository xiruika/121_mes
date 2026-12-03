using DataSet;
using Enity;
using LogModule;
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
    [ComUnit(0, EEndPortType.Signal, "信号读取")]
    public class ComUnit_AcqSignal : ComUnit
    {
        public ComUnit_AcqSignal()
        {
            CurName = "信号读取";
        }

        public ComUnit_AcqSignal(int deviceID)
        {
            DeviceID = deviceID;
        }

        private AddrInfo _Address_Acq;
        [Category("地址设置"), DisplayName("信号读取地址"), Description("信号读取地址，PLC->MES")]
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

        private bool _IsReset = true;
        [Category("操作设置"), DisplayName("信号是否复位"), Description("设备关机信号地址在读取有信号后是否对信号进行复位")]
        public bool IsReset
        {
            get => _IsReset;
            set => _IsReset = value;
        }

        private int _DeviceID = -1;
        [Category("命令设置"), DisplayName("外接设备编号"), Description("接收到信号需要触发的外接设备的编号")]
        public int DeviceID
        {
            get => _DeviceID;
            set => _DeviceID = value;
        }

        private int _OrderID = -1;
        [Category("命令设置"), DisplayName("命令ID"), Description("接收到信号给外接设备发送的命令的编号")]
        public int OrderID
        {
            get => _OrderID;
            set => _OrderID = value;
        }

        private bool _IsSendResult = false;
        [Category("反馈设置"), DisplayName("是否发送结果"), Description("接收到外接设备客户端反馈的结果是否发送给PLC")]
        public bool IsSendResult
        {
            get => _IsSendResult;
            set => _IsSendResult = value;
        }

        private AddrInfo _Address_Result;
        [Category("反馈设置"), DisplayName("结果写入地址"), Description("结果写入地址，MES->PLC")]
        public AddrInfo Address_Result
        {
            get => _Address_Result;
            set => _Address_Result = value;
        }

        private int _DataLength = -1;
        [Category("反馈设置"), DisplayName("数据长度"), Description("接收到外接设备客户端反馈的数据长度要求")]
        public int DataLength
        {
            get => _DataLength;
            set => _DataLength = value;
        }

        private bool _IsSendData = false;
        [Category("反馈设置"), DisplayName("是否发送数据"), Description("接收到外接设备客户端反馈的数据是否发送给PLC")]
        public bool IsSendData
        {
            get => _IsSendData;
            set => _IsSendData = value;
        }

        private AddrInfo _Address_Data;
        [Category("反馈设置"), DisplayName("数据写入地址"), Description("数据写入地址，MES->PLC")]
        public AddrInfo Address_Data
        {
            get => _Address_Data;
            set => _Address_Data = value;
        }

        private bool _IsDataProcess = false;
        [Category("反馈设置"), DisplayName("是否处理数据"), Description("接收到外接设备客户端反馈的数据是否需要预处理")]
        public bool IsDataProcess
        {
            get => _IsDataProcess;
            set => _IsDataProcess = value;
        }

        private string _DataProcessMode = "";
        [Category("反馈设置"), DisplayName("数据处理方式"), Description("数组中所需数据的下标及排序，如所需数据的下标为1和2且下标2的数据排第一位，则填入2,1")]
        public string DataProcessMode
        {
            get => _DataProcessMode;
            set
            {
                _DataProcessMode = value;

                try
                {
                    IndexArr = _DataProcessMode.Split(',').Select(x => int.Parse(x)).ToArray();
                }
                catch
                {
                    IndexArr = new int[0];
                }
            }
        }

        private int[] IndexArr = new int[0];

        public override bool Execute()
        {
            if (!Enable) return false;

            bool ret = false;

            if (_Address_Acq == null) return false;

            object[] value = null;
            bool flag = EndPort.Client.Read(ref value, _Address_Acq);
            if (flag && value[0] is int state)
            {
                if (state == 1)
                {
                    if (_IsReset) flag = EndPort.Client.Write(_Address_Acq, "0");

                    OrderInfoDataKit orderInfoData = new OrderInfoDataKit();
                    orderInfoData.DeviceID = DeviceID;
                    orderInfoData.OrderID = OrderID;

                    string dataInfo = $"PLC地址:{_Address_Acq.AddrLabel} 设备ID:{DeviceID} 命令ID:{OrderID}";
                    TransferLogDataKit infoData = new TransferLogDataKit("PLC->MES", dataInfo);
                    ALogHelper.ReceiveLogData(infoData);
                    Logger.Data.ReceiveTransferData(infoData);

                    EndPort.ReceiveDevOrderInfo(orderInfoData);
                }

                ret = flag;
            }

            return ret;
        }

        public override bool Write(string result, string[] data)
        {
            if (!Enable) return false;

            bool ret = true;

            if (IsSendData && !string.IsNullOrEmpty(result) && result == "1")
            {
                if (_Address_Data != null && data != null && data.Length >= 1)
                {
                    if (IsDataProcess && IndexArr.Length > 0)
                    {
                        string[] dataArr = data[0].Split(',');
                        if (dataArr.Length > IndexArr.Max())
                        {
                            string sendData = dataArr[IndexArr[0]];
                            for (int i = 1; i < IndexArr.Length; i++)
                                sendData += "," + dataArr[IndexArr[i]];

                            string dataInfo = $"PLC地址:{_Address_Data.AddrLabel}  发送数据:{sendData}";
                            TransferLogDataKit infoData = new TransferLogDataKit("MES->PLC", dataInfo);
                            ALogHelper.ReceiveLogData(infoData);
                            Logger.Data.ReceiveTransferData(infoData);

                            ret = EndPort.Client.Write(_Address_Data, sendData);
                        }
                        else
                        {
                            string dataInfo = "数据处理方式与数据长度不匹配！";
                            TransferLogDataKit infoData = new TransferLogDataKit("MES->PLC", dataInfo);
                            ALogHelper.ReceiveLogData(infoData);
                            Logger.Data.ReceiveTransferData(infoData);

                            ret = false;
                        }
                    }
                    else
                    {
                        string dataInfo = $"PLC地址:{_Address_Data.AddrLabel}  发送数据:{data[0]}";
                        TransferLogDataKit infoData = new TransferLogDataKit("MES->PLC", dataInfo);
                        ALogHelper.ReceiveLogData(infoData);
                        Logger.Data.ReceiveTransferData(infoData);

                        ret = EndPort.Client.Write(_Address_Data, data[0].Replace(";", ","));

                        if (_DataLength != -1 && data[0].Length != _DataLength)
                        {
                            dataInfo = $"反馈数据长度有误，设置长度为:{_DataLength}";
                            infoData = new TransferLogDataKit("MES->PLC", dataInfo);
                            ALogHelper.ReceiveLogData(infoData);
                            Logger.Data.ReceiveTransferData(infoData);

                            result = "2";
                        }
                    }
                }
                else
                    ret = false;
            }

            if (!ret) result = "2";

            if (IsSendResult)
            {
                if (_Address_Result != null && !string.IsNullOrEmpty(result))
                {
                    string dataInfo = $"PLC地址:{_Address_Result.AddrLabel}  发送结果:{result}";
                    TransferLogDataKit infoData = new TransferLogDataKit("MES->PLC", dataInfo);
                    ALogHelper.ReceiveLogData(infoData);
                    Logger.Data.ReceiveTransferData(infoData);

                    ret = EndPort.Client.Write(_Address_Result, result) && ret;
                }
                else
                    ret = false;
            }

            return ret;
        }
    }
}
