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
    [ComUnit(5, EEndPortType.Mes, "MES数据读取")]
    public class ComUnit_ReadMData : ComUnit
    {
        public ComUnit_ReadMData()
        {
            CurName = "MES数据读取";
        }

        private AddrInfo _Addr_TriggerReadData;
        [Category("地址设置"), DisplayName("数据读取触发地址"), Description("数据读取触发地址，PLC->CCD")]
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

        private AddrInfo _Addr_ReadIntData;
        [Category("地址设置"), DisplayName("Int数据读取地址"), Description("Int数据读取地址，PLC->CCD")]
        public AddrInfo Addr_ReadIntData
        {
            get => _Addr_ReadIntData;
            set
            {
                if (_Addr_ReadIntData != value)
                {
                    _Addr_ReadIntData = value;
                }
            }
        }

        private AddrInfo _Addr_ReadStrData;
        [Category("地址设置"), DisplayName("String数据读取地址"), Description("String数据读取地址，PLC->CCD")]
        public AddrInfo Addr_ReadStrData
        {
            get => _Addr_ReadStrData;
            set
            {
                if (_Addr_ReadStrData != value)
                {
                    _Addr_ReadStrData = value;
                }
            }
        }

        private EMDataType _DataType;
        [Category("操作设置"), DisplayName("读取数据类型"), Description("读取数据所属类型，极卷数据或电芯数据等")]
        public EMDataType DataType
        {
            get => _DataType;
            set
            {
                if (_DataType != value)
                {
                    _DataType = value;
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

            if (_Addr_TriggerReadData != null && _Addr_ReadIntData != null && _Addr_ReadStrData != null)
            {
                object[] data = new object[0];
                bool ret = EndPort.Client.Read(ref data, _Addr_TriggerReadData);

                if (ret && data.Length > 0)
                {
                    if (data[0] is int flag)
                    {
                        if (flag == 1)
                        {
                            object[] intData = new object[0];
                            object[] strData = new object[0];

                            ret = EndPort.Client.Read(ref intData, _Addr_ReadIntData);
                            ret = ret && EndPort.Client.Read(ref strData, _Addr_ReadStrData);

                            if (ret && intData.Length > 0 && strData.Length > 0)
                            {
                                string[] dataArr = (strData.Concat(intData)).Select(x => x.ToString()).ToArray();
                                dataArr[0] = MesParam.Instance.MachineNo;

                                switch (_DataType)
                                {
                                    case EMDataType.Coil:
                                        {
                                            DiecuttingDataKit DiecuttingData = new DiecuttingDataKit();
                                            DiecuttingData.SetValue(dataArr);

                                            Logger.Data.ReceiveTransferData(DiecuttingData);
                                        }
                                        break;
                                    case EMDataType.Battery:
                                        {
                                            LaminationDataKit LaminationData = new LaminationDataKit();
                                            LaminationData.SetValue(dataArr);

                                            Logger.Data.ReceiveTransferData(LaminationData);
                                        }
                                        break;
                                    case EMDataType.Exclude:
                                        {
                                            ExcludeInfoDataKit ExcludeInfoData = new ExcludeInfoDataKit();
                                            ExcludeInfoData.SetValue(dataArr);

                                            Logger.Data.ReceiveTransferData(ExcludeInfoData);
                                        }
                                        break;
                                    default:
                                        ret = false;
                                        break;
                                }
                            }

                            if (_IsReset) ret = EndPort.Client.Write(_Addr_TriggerReadData, "2") && ret;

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
    }
}
