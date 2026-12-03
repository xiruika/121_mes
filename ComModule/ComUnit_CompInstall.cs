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
    [ComUnit(7, EEndPortType.Signal, "零部件上下机")]
    public class ComUnit_CompInstall : ComUnit
    {
        public ComUnit_CompInstall()
        {
            CurName = "零部件上机";
        }

        private AddrInfo _Address_Acq;
        [Category("上机地址设置"), DisplayName("扫码信号地址"), Description("扫码信号地址，PLC->MES")]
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

        private AddrInfo _Address_Install;
        [Category("上机地址设置"), DisplayName("上机触发地址"), Description("上机触发地址，PLC->MES")]
        public AddrInfo Address_Install
        {
            get => _Address_Install;
            set
            {
                if (_Address_Install != value)
                {
                    _Address_Install = value;
                }
            }
        }

        private AddrInfo _Address_ComponentCode;
        [Category("上机地址设置"), DisplayName("零部件条码地址"), Description("零部件条码地址，PLC->MES")]
        public AddrInfo Address_ComponentCode
        {
            get => _Address_ComponentCode;
            set
            {
                if (_Address_ComponentCode != value)
                {
                    _Address_ComponentCode = value;
                }
            }
        }

        private AddrInfo _Address_Removal;
        [Category("下机地址设置"), DisplayName("下机触发地址"), Description("下机触发地址，PLC->MES")]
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

        private AddrInfo _Address_RemovalCode;
        [Category("下机地址设置"), DisplayName("下机条码地址"), Description("下机条码地址，PLC->MES")]
        public AddrInfo Address_RemovalCode
        {
            get => _Address_RemovalCode;
            set
            {
                if (_Address_RemovalCode != value)
                {
                    _Address_RemovalCode = value;
                }
            }
        }

        private AddrInfo _Address_RemovalState;
        [Category("下机地址设置"), DisplayName("下机状态地址"), Description("下机状态地址，PLC->MES")]
        public AddrInfo Address_RemovalState
        {
            get => _Address_RemovalState;
            set
            {
                if (_Address_RemovalState != value)
                {
                    _Address_RemovalState = value;
                }
            }
        }

        private AddrInfo _Address_RemovalQty;
        [Category("下机地址设置"), DisplayName("已使用次数地址"), Description("已使用次数地址，PLC->MES")]
        public AddrInfo Address_RemovalQty
        {
            get => _Address_RemovalQty;
            set
            {
                if (_Address_RemovalQty != value)
                {
                    _Address_RemovalQty = value;
                }
            }
        }

        private bool _IsReset = true;
        [Category("操作设置"), DisplayName("信号是否复位"), Description("触发地址在读取有信号后是否对信号进行复位")]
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

        private EScanType _ScanType = EScanType.None;
        [Category("命令设置"), DisplayName("零部件类型"), Description("接收的信号表示当前属于哪种零部件上/下机")]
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

        private bool _IsSendInstallResult = false;
        [Category("上机反馈设置"), DisplayName("是否发送上机结果"), Description("零部件上机结果是否发送给PLC")]
        public bool IsSendInstallResult
        {
            get => _IsSendInstallResult;
            set => _IsSendInstallResult = value;
        }

        private AddrInfo _Address_InstallResult;
        [Category("上机反馈设置"), DisplayName("上机结果写入地址"), Description("上机结果写入地址，MES->PLC")]
        public AddrInfo Address_InstallResult
        {
            get => _Address_InstallResult;
            set => _Address_InstallResult = value;
        }

        private bool _IsSendCode = false;
        [Category("上机反馈设置"), DisplayName("是否发送上机条码"), Description("零部件上机条码是否发送给PLC")]
        public bool IsSendCode
        {
            get => _IsSendCode;
            set => _IsSendCode = value;
        }

        private AddrInfo _Address_Data;
        [Category("上机反馈设置"), DisplayName("上机条码写入地址"), Description("上机条码写入地址，MES->PLC")]
        public AddrInfo Address_Data
        {
            get => _Address_Data;
            set => _Address_Data = value;
        }

        private bool _IsSendQty = false;
        [Category("上机反馈设置"), DisplayName("是否发送零部件参数"), Description("接收到零部件参数是否发送给PLC")]
        public bool IsSendQty
        {
            get => _IsSendQty;
            set => _IsSendQty = value;
        }

        private AddrInfo _Address_MaxQty;
        [Category("上机反馈设置"), DisplayName("最大使用次数写入地址"), Description("最大使用次数写入地址，PLC->MES")]
        public AddrInfo Address_MaxQty
        {
            get => _Address_MaxQty;
            set
            {
                if (_Address_MaxQty != value)
                {
                    _Address_MaxQty = value;
                }
            }
        }

        private AddrInfo _Address_AlertQty;
        [Category("上机反馈设置"), DisplayName("预警次数写入地址"), Description("预警次数写入地址，PLC->MES")]
        public AddrInfo Address_AlertQty
        {
            get => _Address_AlertQty;
            set
            {
                if (_Address_AlertQty != value)
                {
                    _Address_AlertQty = value;
                }
            }
        }

        private AddrInfo _Address_UsedQty;
        [Category("上机反馈设置"), DisplayName("已使用次数写入地址"), Description("已使用次数写入地址，PLC->MES")]
        public AddrInfo Address_UsedQty
        {
            get => _Address_UsedQty;
            set
            {
                if (_Address_UsedQty != value)
                {
                    _Address_UsedQty = value;
                }
            }
        }

        private bool _IsSendRemovalResult = false;
        [Category("下机反馈设置"), DisplayName("是否发送下机结果"), Description("零部件下机结果是否发送给PLC")]
        public bool IsSendRemovalResult
        {
            get => _IsSendRemovalResult;
            set => _IsSendRemovalResult = value;
        }

        private AddrInfo _Address_RemovalResult;
        [Category("下机反馈设置"), DisplayName("下机结果写入地址"), Description("下机结果写入地址，MES->PLC")]
        public AddrInfo Address_RemovalResult
        {
            get => _Address_RemovalResult;
            set => _Address_RemovalResult = value;
        }

        public DateTime toolingUsageTime = DateTime.Now;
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

            if (_Address_Install != null && !string.IsNullOrEmpty(_Address_Install.AddrLabel) &&
                _Address_ComponentCode != null && !string.IsNullOrEmpty(_Address_ComponentCode.AddrLabel))
            {
                object[] value = null;
                bool flag = EndPort.Client.Read(ref value, _Address_Install);
                if (flag && value[0] is int state)
                {
                    if (state == 1)
                    {
                        if (_IsReset) flag = EndPort.Client.Write(_Address_Install, "0");

                        if ((DateTime.Now - dateTime).TotalMilliseconds > _FoolProofTime)
                        {
                            dateTime = DateTime.Now;

                            value = new object[0];
                            flag = EndPort.Client.Read(ref value, _Address_ComponentCode);

                            string code = "";
                            if (flag && value.Length > 0)
                                code = value[0].ToString();

                            if (code.Length > 0 && code.Length >= _CodeLength)
                            {
                                InstallCodeDataKit installCodeData = new InstallCodeDataKit();
                                installCodeData.Time = DateTime.Now;
                                installCodeData.InstallCode = code;
                                installCodeData.ScanType = _ScanType;

                                string dataInfo = $"PLC地址:{_Address_ComponentCode.AddrLabel} 扫码类型:{Enum.GetName(typeof(EScanType), _ScanType)} 零部件条码:{code}";
                                TransferLogDataKit infoData = new TransferLogDataKit("PLC->MES", dataInfo);
                                ALogHelper.ReceiveLogData(infoData);
                                Logger.Data.ReceiveTransferData(infoData);

                                EndPort.ReceiveInstallCode(installCodeData);
                            }
                            else
                            {
                                string dataInfo = $"零部件条码长度有误:{code.Length}";
                                TransferLogDataKit infoData = new TransferLogDataKit("PLC->MES", dataInfo);
                                ALogHelper.ReceiveLogData(infoData);
                                Logger.Data.ReceiveTransferData(infoData);
                            }
                        }
                    }
                }

                ret = flag;
            }

            if (_Address_Removal != null && !string.IsNullOrEmpty(_Address_Removal.AddrLabel))
            {
                object[] value = null;
                bool flag = EndPort.Client.Read(ref value, _Address_Removal);

                if (flag && value[0] is int state)
                {
                    if (state == 1)
                    {
                        if (_IsReset) flag = EndPort.Client.Write(_Address_Removal, "0");

                        object[] code = null, qty = null;
                        flag = EndPort.Client.Read(ref code, _Address_RemovalCode);
                        flag = EndPort.Client.Read(ref qty, _Address_RemovalState) && flag;

                        if (flag && code.Length > 0 && qty.Length > 0)
                        {
                            EquipUnloadDataKit equipUnloadData = new EquipUnloadDataKit();
                            equipUnloadData.Time = DateTime.Now;
                            equipUnloadData.Code = code[0].ToString();
                            equipUnloadData.Qty = qty[0].ToString();
                            equipUnloadData.ScanType = _ScanType;
                            equipUnloadData.DataType = 1;

                            string dataInfo = $"PLC地址:{_Address_ComponentCode.AddrLabel} 下机类型:{Enum.GetName(typeof(EScanType), _ScanType)} 零部件条码:{code[0].ToString()}";
                            TransferLogDataKit infoData = new TransferLogDataKit("PLC->MES", dataInfo);
                            ALogHelper.ReceiveLogData(infoData);
                            Logger.Data.ReceiveTransferData(infoData);

                            EndPort.ReceiveUnloadSignal(equipUnloadData);
                        }
                    }

                    ret = flag;
                }
            }

            if (MesParam.Instance.ToolingUsageDict.ContainsKey(_ScanType) && MesParam.Instance.ToolingUsageDict[_ScanType])
            {
                if ((DateTime.Now - toolingUsageTime).TotalSeconds > MesParam.Instance.UploadToolUsageTimeSpan)
                {
                    toolingUsageTime = DateTime.Now;

                    if (_Address_RemovalCode != null && !string.IsNullOrEmpty(_Address_RemovalCode.AddrLabel) &&
                        _Address_RemovalQty != null && !string.IsNullOrEmpty(_Address_RemovalQty.AddrLabel))
                    {
                        bool flag = true;
                        object[] code = null, qty = null;
                        flag = EndPort.Client.Read(ref code, _Address_RemovalCode);
                        flag = EndPort.Client.Read(ref qty, _Address_RemovalQty) && flag;

                        if (flag && code.Length > 0 && qty.Length > 0)
                        {
                            flag = EndPort.Client.Write(_Address_RemovalQty, "0");

                            EquipUnloadDataKit equipUnloadData = new EquipUnloadDataKit();
                            equipUnloadData.Time = DateTime.Now;
                            equipUnloadData.Code = code[0].ToString();
                            equipUnloadData.Qty = qty[0].ToString();
                            equipUnloadData.ScanType = _ScanType;
                            equipUnloadData.DataType = 2;

                            if (flag)
                            {
                                string dataInfo = $"PLC地址:{_Address_RemovalQty.AddrLabel} 零部件类型:{Enum.GetName(typeof(EScanType), _ScanType)} 已使用次数清零！";
                                TransferLogDataKit infoData = new TransferLogDataKit("MES->PLC", dataInfo);
                                ALogHelper.ReceiveLogData(infoData);
                                Logger.Data.ReceiveTransferData(infoData);
                            }

                            EndPort.ReceiveUnloadSignal(equipUnloadData);
                        }
                    }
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
                if (IsSendQty && !string.IsNullOrEmpty(result) && result == "1")
                {
                    if (data != null && data.Length >= 3)
                    {
                        if (_Address_MaxQty != null)
                        {
                            ret = EndPort.Client.Write(_Address_MaxQty, data[0]);

                            if (ret)
                            {
                                string dataInfo = $"PLC地址:{_Address_MaxQty.AddrLabel}  发送最大使用次数:{data[0]}";
                                TransferLogDataKit infoData = new TransferLogDataKit("MES->PLC", dataInfo);
                                ALogHelper.ReceiveLogData(infoData);
                                Logger.Data.ReceiveTransferData(infoData);
                            }
                        }

                        if (_Address_AlertQty != null)
                        {
                            ret = EndPort.Client.Write(_Address_AlertQty, data[1]);

                            if (ret)
                            {
                                string dataInfo = $"PLC地址:{_Address_AlertQty.AddrLabel}  发送预警次数:{data[1]}";
                                TransferLogDataKit infoData = new TransferLogDataKit("MES->PLC", dataInfo);
                                ALogHelper.ReceiveLogData(infoData);
                                Logger.Data.ReceiveTransferData(infoData);
                            }
                        }

                        if (_Address_UsedQty != null)
                        {
                            ret = EndPort.Client.Write(_Address_UsedQty, data[2]);

                            if (ret)
                            {
                                string dataInfo = $"PLC地址:{_Address_UsedQty.AddrLabel}  发送已使用次数:{data[2]}";
                                TransferLogDataKit infoData = new TransferLogDataKit("MES->PLC", dataInfo);
                                ALogHelper.ReceiveLogData(infoData);
                                Logger.Data.ReceiveTransferData(infoData);
                            }
                        }
                    }
                    else
                        ret = false;
                }

                if (IsSendCode && ret && !string.IsNullOrEmpty(result) && result == "1")
                {
                    if (_Address_Data != null && data != null && data.Length >= 4)
                    {
                        ret = EndPort.Client.Write(_Address_Data, data[3]);

                        if (ret)
                        {
                            string dataInfo = $"PLC地址:{_Address_Data.AddrLabel}  发送零部件条码:{data[3]}";
                            TransferLogDataKit infoData = new TransferLogDataKit("MES->PLC", dataInfo);
                            ALogHelper.ReceiveLogData(infoData);
                            Logger.Data.ReceiveTransferData(infoData);
                        }
                    }
                    else
                        ret = false;
                }

                if (IsSendInstallResult && ret)
                {
                    if (_Address_InstallResult != null && !string.IsNullOrEmpty(result))
                    {
                        ret = EndPort.Client.Write(_Address_InstallResult, result);

                        if (ret)
                        {
                            string dataInfo = $"PLC地址:{_Address_InstallResult.AddrLabel}  发送零部件上机结果:{result}";
                            TransferLogDataKit infoData = new TransferLogDataKit("MES->PLC", dataInfo);
                            ALogHelper.ReceiveLogData(infoData);
                            Logger.Data.ReceiveTransferData(infoData);
                        }
                    }
                    else
                        ret = false;
                }

                if (result == "1" && _Address_ComponentCode != null && !string.IsNullOrEmpty(_Address_ComponentCode.AddrLabel))
                {
                    EndPort.Client.Write(_Address_ComponentCode, "");
                }

                if (!string.IsNullOrEmpty(result) && result == "1")
                {
                    if (MesParam.Instance.ToolingUsageDict.ContainsKey(_ScanType))
                    {
                        if (!MesParam.Instance.ToolingUsageDict[_ScanType])
                        {
                            toolingUsageTime = DateTime.Now;
                            MesParam.Instance.ToolingUsageDict[_ScanType] = true;
                        }
                    }
                }
            }
            else
            {
                if (_IsSendRemovalResult)
                {
                    if (_Address_RemovalResult != null && !string.IsNullOrEmpty(_Address_RemovalResult.AddrLabel) && !string.IsNullOrEmpty(result))
                    {
                        ret = EndPort.Client.Write(_Address_RemovalResult, result);

                        if (ret)
                        {
                            string dataInfo = $"PLC地址:{_Address_RemovalResult.AddrLabel}  发送{Enum.GetName(typeof(EScanType), _ScanType)}下机结果:{result}";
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
