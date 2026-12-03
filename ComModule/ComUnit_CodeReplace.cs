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
using static DataSet.ParamSet_Mes;

namespace ComModule
{
    [Serializable]
    [ComUnit(6, EEndPortType.Mes, "电芯码读取替换")]
    public class ComUnit_CodeReplace : ComUnit
    {
        public ComUnit_CodeReplace()
        {
            CurName = "电芯码读取替换";
        }

        private AddrInfo _Addr_TriggerReadData;
        [Category("地址设置"), DisplayName("读取替换触发地址"), Description("读取替换触发地址，PLC->CCD")]
        public AddrInfo Addr_TriggerReadData
        {
            get => _Addr_TriggerReadData;
            set
            {
                if (_Addr_TriggerReadData != value)
                {
                    _Addr_TriggerReadData = value;
                }
            }
        }

        private AddrInfo _Addr_ReadCodeData;
        [Category("地址设置"), DisplayName("电芯条码读取地址"), Description("电芯条码读取地址，PLC->CCD")]
        public AddrInfo Addr_ReadCodeData
        {
            get => _Addr_ReadCodeData;
            set
            {
                if (_Addr_ReadCodeData != value)
                {
                    _Addr_ReadCodeData = value;
                }
            }
        }

        private AddrInfo _Addr_ReadNumData;
        [Category("地址设置"), DisplayName("电芯编码读取地址"), Description("电芯编码读取地址，PLC->CCD")]
        public AddrInfo Addr_ReadNumData
        {
            get => _Addr_ReadNumData;
            set
            {
                if (_Addr_ReadNumData != value)
                {
                    _Addr_ReadNumData = value;
                }
            }
        }

        private AddrInfo _Addr_CodeScanTime;
        [Category("地址设置"), DisplayName("二维码扫码时间地址"), Description("二维码扫码时间地址，PLC->CCD")]
        public AddrInfo Addr_CodeScanTime
        {
            get => _Addr_CodeScanTime;
            set
            {
                if (_Addr_CodeScanTime != value)
                {
                    _Addr_CodeScanTime = value;
                }
            }
        }

        private AddrInfo _Addr_MaterialCode;
        [Category("地址设置"), DisplayName("物料条码地址"), Description("物料条码地址，PLC->CCD")]
        public AddrInfo Addr_MaterialCode
        {
            get => _Addr_MaterialCode;
            set
            {
                if (_Addr_MaterialCode != value)
                {
                    _Addr_MaterialCode = value;
                }
            }
        }

        private AddrInfo _Addr_MaterialUseQty;
        [Category("地址设置"), DisplayName("物料消耗数量地址"), Description("物料消耗数量地址，PLC->CCD")]
        public AddrInfo Addr_MaterialUseQty
        {
            get => _Addr_MaterialUseQty;
            set
            {
                if (_Addr_MaterialUseQty != value)
                {
                    _Addr_MaterialUseQty = value;
                }
            }
        }

        private AddrInfo _Addr_MaterialUseUp;
        [Category("地址设置"), DisplayName("物料完成消耗标志地址"), Description("物料完成消耗标志地址，PLC->CCD")]
        public AddrInfo Addr_MaterialUseUp
        {
            get => _Addr_MaterialUseUp;
            set
            {
                if (_Addr_MaterialUseUp != value)
                {
                    _Addr_MaterialUseUp = value;
                }
            }
        }

        private AddrInfo _Addr_BatteryNGType;
        [Category("地址设置"), DisplayName("电芯NG类型地址"), Description("电芯NG类型地址，PLC->CCD")]
        public AddrInfo Addr_BatteryNGType
        {
            get => _Addr_BatteryNGType;
            set
            {
                if (_Addr_BatteryNGType != value)
                {
                    _Addr_BatteryNGType = value;
                }
            }
        }

        private AddrInfo _Addr_ReadFinishFlag;
        [Category("地址设置"), DisplayName("电芯出站结果地址"), Description("电芯出站结果地址，CCD->PLC")]
        public AddrInfo Addr_ReadFinish
        {
            get => _Addr_ReadFinishFlag;
            set
            {
                if (_Addr_ReadFinishFlag != value)
                {
                    _Addr_ReadFinishFlag = value;
                }
            }
        }

        private bool _IsReset = true;
        [Category("操作设置"), DisplayName("信号是否复位"), Description("数据读取完成后是否对触发地址进行复位")]
        public bool IsReset
        {
            get => _IsReset;
            set => _IsReset = value;
        }

        public override bool Execute()
        {
            if (!Enable) return false;

            if (_Addr_TriggerReadData != null && _Addr_ReadCodeData != null && _Addr_ReadNumData != null)
            {
                object[] data = new object[0];
                bool ret = EndPort.Client.Read(ref data, _Addr_TriggerReadData);

                if (ret && data.Length > 0)
                {
                    if (data[0] is int flag)
                    {
                        if (flag == 1)
                        {
                            ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE, AlarmInfoDataKit.MSG_LEVEL_INFO,
                                                      "电芯出站触发", "电芯出站");

                            if (_IsReset) ret = EndPort.Client.Write(_Addr_TriggerReadData, "0");

                            object[] codeData = new object[0];
                            object[] numData = new object[0];
                            object[] codeScanTime = new object[0];
                            object[] materialCode = new object[0];
                            object[] materialUseQty = new object[0];
                            object[] materialUseUp = new object[0];
                            object[] batteryNGType = new object[0];

                            ret = ret && EndPort.Client.Read(ref codeData, _Addr_ReadCodeData);
                            ret = ret && EndPort.Client.Read(ref numData, _Addr_ReadNumData);

                            if (_Addr_CodeScanTime != null && !string.IsNullOrEmpty(_Addr_CodeScanTime.AddrLabel) &&
                                _Addr_MaterialCode != null && !string.IsNullOrEmpty(_Addr_MaterialCode.AddrLabel) &&
                                _Addr_MaterialUseQty != null && !string.IsNullOrEmpty(_Addr_MaterialUseQty.AddrLabel) &&
                                _Addr_MaterialUseUp != null && !string.IsNullOrEmpty(_Addr_MaterialUseUp.AddrLabel) &&
                                _Addr_BatteryNGType != null && !string.IsNullOrEmpty(_Addr_BatteryNGType.AddrLabel))
                            {
                                ret = ret && EndPort.Client.Read(ref codeScanTime, _Addr_CodeScanTime);
                                ret = ret && EndPort.Client.Read(ref materialCode, _Addr_MaterialCode);
                                ret = ret && EndPort.Client.Read(ref materialUseQty, _Addr_MaterialUseQty);
                                ret = ret && EndPort.Client.Read(ref materialUseUp, _Addr_MaterialUseUp);
                                ret = ret && EndPort.Client.Read(ref batteryNGType, _Addr_BatteryNGType);
                            }

                            if (ret && codeData.Length > 0 && numData.Length > 0)
                            {
                                CodeReplaceDataKit codeReplaceData = new CodeReplaceDataKit();
                                codeReplaceData.dateTime = DateTime.Now;
                                codeReplaceData.batteryCode = codeData[0].ToString();
                                codeReplaceData.batteryNum = numData[0].ToString();

                                if (codeScanTime.Length > 0 && materialCode.Length > 0 && materialUseQty.Length > 0 &&
                                    materialUseUp.Length > 0 && batteryNGType.Length > 0)
                                {
                                    codeReplaceData.codeScanTime = codeScanTime[0].ToString();
                                    codeReplaceData.batteryNGType = batteryNGType[0].ToString();

                                    if (materialCode.Length == materialUseQty.Length &&
                                        materialCode.Length == materialUseUp.Length)
                                    {
                                        List<string> materialCodeList = new List<string>();
                                        List<string> materialUseQtyList = new List<string>();
                                        List<string> materialUseUpList = new List<string>();

                                        for (int i = 0; i < materialCode.Length; i++)
                                        {
                                            double materialuseQty = 0;
                                            if (!string.IsNullOrEmpty(materialCode[i].ToString()) &&
                                                !string.IsNullOrEmpty(materialUseUp[i].ToString()) &&
                                                double.TryParse(materialUseQty[i].ToString(), out materialuseQty))
                                            {
                                                materialCodeList.Add(materialCode[i].ToString());
                                                materialUseQtyList.Add((materialuseQty / 100.0).ToString());
                                                materialUseUpList.Add(materialUseUp[i].ToString());
                                            }
                                        }

                                        codeReplaceData.materialCode = materialCodeList.ToArray();
                                        codeReplaceData.materialUseQty = materialUseQtyList.ToArray();
                                        codeReplaceData.materialUseUp = materialUseUpList.ToArray();

                                        //codeReplaceData.materialCode = new string[materialCode.Length];
                                        //codeReplaceData.materialUseQty = new string[materialCode.Length];
                                        //codeReplaceData.materialUseUp = new string[materialCode.Length];

                                        //materialCode.Select(x => x.ToString()).ToArray().CopyTo(codeReplaceData.materialCode, 0);
                                        //materialUseQty.Select(x => (double.Parse(x.ToString()) / 1000.0).ToString()).ToArray().CopyTo(codeReplaceData.materialUseQty, 0);
                                        //materialUseUp.Select(x => x.ToString()).ToArray().CopyTo(codeReplaceData.materialUseUp, 0);
                                    }
                                }

                                ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                                          AlarmInfoDataKit.MSG_LEVEL_INFO,
                                                          $"电芯编码：{numData[0]} -> 电芯条码：{codeData[0]}",
                                                          "电芯二维码替换");

                                lock (MesParam.Instance.CodeReplaceLock)
                                {
                                    MesParam.Instance.CodeReplaceDataList.Add(codeReplaceData);
                                    MesParam.Instance.SaveParam();
                                }
                            }

                            return ret;
                        }

                        return true;
                    }
                }
                else
                    return false;
            }

            return false;
        }

        public override bool Write(string result, string[] data)
        {
            if (!Enable) return false;

            bool ret = true;

            if (_Addr_ReadFinishFlag != null && !string.IsNullOrEmpty(_Addr_ReadFinishFlag.AddrLabel))
            {
                if (!string.IsNullOrEmpty(result))
                {
                    ret = EndPort.Client.Write(_Addr_ReadFinishFlag, result);

                    if (ret)
                    {
                        ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                                  AlarmInfoDataKit.MSG_LEVEL_INFO,
                                                  $"发送出站结果：{result}", "电芯二维码替换");
                    }
                }
            }

            return ret;
        }
    }
}
