using MYSocket;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Xml.Serialization;
using static System.Collections.Specialized.BitVector32;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace DataSet
{
    public delegate void OrderInfoDataReceivedHandler(OrderInfoDataKit devFeedbackData);
    public delegate void ScanSignalReceivedHandler(ScanSignalDataKit scanSignalData);
    public delegate void UnloadSignalReceivedHandler(EquipUnloadDataKit equipUnloadData);
    public delegate void InstallCodeReceivedHandler(InstallCodeDataKit installCodeData);

    public enum EEndPortType
    {
        Signal,
        Mes
    }

    public enum EScanType
    {
        AnoTabCut = -2,
        AnoElecCut = -3,
        CatTabCut = -4,
        CatElecCut = -5,
        C_SepaCut = -6,
        D_SepaCut = -7,
        E_SepaCut = -8,
        CodeTapeCut = -9,
        None = -1,
        AnoCoil,
        CatCoil,
        C_Sepa,
        D_Sepa,
        E_Sepa,
        C_Tape,
        D_Tape,
        E_Tape,
        AnoOrder,
        CatOrder,
        C_Tape2,
        D_Tape2,
        E_Tape2,
        AnoCoil2,
        CatCoil2,
        C_Sepa2,
        D_Sepa2,
        E_Sepa2
    }

    public enum EMDataType
    {
        Coil,
        Battery,
        Exclude
    }

    public class ScanSignalDataKit
    {
        public DateTime Time;
        public bool ValidFlag;
        public int DeviceID;
        public EScanType ScanType;
    }

    public class InstallCodeDataKit
    {
        public DateTime Time;
        public string InstallCode;
        public EScanType ScanType;
    }

    public class EquipUnloadDataKit
    {
        /// <summary>0:设备下料数据,1:零部件下机数据,2:零部件寿命数据</summary>
        public int DataType;

        public DateTime Time;
        public string Code;
        public string Qty;
        public EScanType ScanType;
    }

    public class ScanCodeDataKit
    {
        public DateTime Time;
        public int DeviceID;
        public bool Result;
        public string CodeData;
    }

    public class NetInfo
    {
        private string _NetIP = "127.0.0.1";
        [DisplayName("NetIP"), Description("此网口设置的IP地址")]
        public string NetIP
        {
            get => _NetIP;
            set => _NetIP = value;
        }

        private int _NetPort = 8001;
        [DisplayName("NetPort"), Description("此网口设置的端口号")]
        public int NetPort
        {
            get => _NetPort;
            set => _NetPort = value;
        }
    }

    public class StatisticsResult : TransferDataKit
    {
        public DateTime Date;
        public string Station;
        public bool ValidFlag;
        public bool Result;
        public string NGReason;
        public string BatteryCode;
        public string Remark;

        public StatisticsResult()
        {
            Date = DateTime.Now;
            Station = "C";
            ValidFlag = true;
            Result = true;
            NGReason = "";
            BatteryCode = "";
            Remark = "";
        }

        public override void Init()
        {
            Date = DateTime.Now;
            Station = "C";
            ValidFlag = true;
            Result = true;
            NGReason = "";
            BatteryCode = "";
            Remark = "";
        }

        public override string GetFullPath()
        {
            string DateStr = Date.ToString("yyyy-MM-dd");
            if (PublicVar.Instance.Enable_AppendPrefixForDateFolder)
                DateStr = $"{PublicVar.Instance.MachineNo}_{PublicVar.Instance.AppName}_{PublicVar.Instance.DataDir}_{DateStr}";

            return $"{PublicVar.Instance.GetRootPath()}{PublicVar.Instance.DataDir}\\{DateStr}\\NG电芯数据\\" +
                   $"{PublicVar.Instance.MachineNo}_NG电芯统计记录_{Date:yyyyMMdd}";
        }

        public override string[] GetHeadTitle()
        {
            return new string[] { "日期", "时间", "类型", "电芯二维码", "备注" };
        }

        public override string[] GetValue()
        {
            return new string[] { Date.ToString("MM-dd"),
                                  Date.ToString("HH:mm:ss:fff"),
                                  NGReason,
                                  BatteryCode,
                                  Remark };
        }
    }

    public struct Statistics
    {
        public string Name;
        public string Date;
        public int TotalNum;
        public int NgNum;
        public int OkNum;
        public double NgRatio;
        public double OkRatio;
        public bool Result;

        public Statistics(string _name)
        {
            Name = _name;
            Date = DateTime.Now.ToString("yyyy-MM-dd");
            TotalNum = 0;
            NgNum = 0;
            OkNum = 0;
            NgRatio = 0;
            OkRatio = 0;
            Result = true;
        }

        public void Init(int days = 0)
        {
            Date = DateTime.Now.AddDays(days).ToString("yyyy-MM-dd");
            TotalNum = 0;
            NgNum = 0;
            OkNum = 0;
            NgRatio = 0;
            OkRatio = 0;
        }

        public void Clear()
        {
            TotalNum = 0;
            NgNum = 0;
            OkNum = 0;
            NgRatio = 0;
            OkRatio = 0;
        }

        /// <summary>
        /// 方法用于累加总数及NG数量时用
        /// </summary>
        public void Calc()
        {
            if (TotalNum == 0)
                return;

            OkNum = TotalNum - NgNum;
            OkRatio = double.Parse((100.0 * OkNum / TotalNum).ToString("f2"));
            NgRatio = double.Parse((100 - OkRatio).ToString("f2"));
        }

        public void AddNG()
        {
            NgNum = NgNum + 1;
        }

        public void AddOK()
        {
            OkNum = OkNum + 1;
        }

        public void AddTotal()
        {
            TotalNum = TotalNum + 1;
        }

        public string Collection()
        {
            string data = "";
            Calc();  //计算一下以获取最新数据
            data += "\r" + Name + ",";
            data += TotalNum.ToString() + ",";
            data += OkNum.ToString() + ",";
            data += NgNum.ToString() + ",";
            data += OkRatio.ToString() + ",";
            data += NgRatio.ToString();

            return data;
        }
    }

    public class StatisticsInfo : TransferDataKit
    {
        public DateTime Date;
        public string Reason;
        public int Count;
        public string BatteryCode;
        public string Remark;

        public override string GetFullPath()
        {
            string DateStr = Date.ToString("yyyy-MM-dd");
            if (PublicVar.Instance.Enable_AppendPrefixForDateFolder)
                DateStr = $"{PublicVar.Instance.MachineNo}_{PublicVar.Instance.AppName}_{PublicVar.Instance.DataDir}_{DateStr}";

            return $"{PublicVar.Instance.GetRootPath()}{PublicVar.Instance.DataDir}\\{DateStr}\\NG电芯数据\\" +
                   $"{PublicVar.Instance.MachineNo}_NG电芯统计记录_{Date:yyyyMMdd}";
        }

        public override string[] GetHeadTitle()
        {
            return new string[] { "日期", "时间", "类型", "计数", "电芯二维码", "备注" };
        }

        public override string[] GetValue()
        {
            return new string[] { Date.ToString("MM-dd"),
                                  Date.ToString("HH:mm:ss.fff"),
                                  Reason,
                                  Count.ToString(),
                                  BatteryCode,
                                  Remark };
        }
    }

    public class StatisticsDataKit_Battery
    {
        public string Name;
        public string Shift;

        public Statistics Total_All;

        public Statistics Total_C;
        public Statistics BatteryAlign_C;
        public Statistics BatteryShort_C;
        public Statistics BatteryWeigh_C;
        public Statistics Total_D;
        public Statistics BatteryAlign_D;
        public Statistics BatteryShort_D;
        public Statistics BatteryWeigh_D;
        public Statistics Total_E;
        public Statistics BatteryAlign_E;
        public Statistics BatteryShort_E;
        public Statistics BatteryWeigh_E;

        [XmlIgnore]
        private object saveLock;
        public List<StatisticsInfo> Details;

        public StatisticsDataKit_Battery()
        {
            Total_All = new Statistics("整机产量总计");

            Total_C = new Statistics("C工位产量总计");
            BatteryAlign_C = new Statistics("C工位电芯对齐度");
            BatteryShort_C = new Statistics("C工位电芯短路测试");
            BatteryWeigh_C = new Statistics("C工位电芯称重测试");
            Total_D = new Statistics("D工位产量总计");
            BatteryAlign_D = new Statistics("D工位电芯对齐度");
            BatteryShort_D = new Statistics("D工位电芯短路测试");
            BatteryWeigh_D = new Statistics("D工位电芯称重测试");
            Total_E = new Statistics("E工位产量总计");
            BatteryAlign_E = new Statistics("E工位电芯对齐度");
            BatteryShort_E = new Statistics("E工位电芯短路测试");
            BatteryWeigh_E = new Statistics("E工位电芯称重测试");

            saveLock = new object();
            Details = new List<StatisticsInfo>();
        }

        public StatisticsDataKit_Battery(string _name, string _shift)
        {
            Name = _name;
            Shift = _shift;

            Total_All = new Statistics(Shift);

            Total_C = new Statistics("C工位产量总计");
            BatteryAlign_C = new Statistics("C工位电芯对齐度");
            BatteryShort_C = new Statistics("C工位电芯短路测试");
            BatteryWeigh_C = new Statistics("C工位电芯称重测试");
            Total_D = new Statistics("D工位产量总计");
            BatteryAlign_D = new Statistics("D工位电芯对齐度");
            BatteryShort_D = new Statistics("D工位电芯短路测试");
            BatteryWeigh_D = new Statistics("D工位电芯称重测试");
            Total_E = new Statistics("E工位产量总计");
            BatteryAlign_E = new Statistics("E工位电芯对齐度");
            BatteryShort_E = new Statistics("E工位电芯短路测试");
            BatteryWeigh_E = new Statistics("E工位电芯称重测试");

            saveLock = new object();
            Details = new List<StatisticsInfo>();
        }

        public string GetXMLPath()
        {
            return Application.StartupPath + "\\Solution\\" + $"{Name + "\\" + Name + "_" + Shift + "_Statistics"}.xml";
        }

        public string[] GetStatisticsNames()
        {
            return new string[]
            {
                Total_All.Name,
                Total_C.Name,
                BatteryAlign_C.Name,
                BatteryShort_C.Name,
                BatteryWeigh_C.Name,
                Total_D.Name,
                BatteryAlign_D.Name,
                BatteryShort_D.Name,
                BatteryWeigh_D.Name,
                Total_E.Name,
                BatteryAlign_E.Name,
                BatteryShort_E.Name,
                BatteryWeigh_E.Name
            };
        }

        public string[] GetValue()
        {
            return new string[]
            {
                Total_All.Collection(),
                Total_C.Collection(),
                BatteryAlign_C.Collection(),
                BatteryShort_C.Collection(),
                BatteryWeigh_C.Collection(),
                Total_D.Collection(),
                BatteryAlign_D.Collection(),
                BatteryShort_D.Collection(),
                BatteryWeigh_D.Collection(),
                Total_E.Collection(),
                BatteryAlign_E.Collection(),
                BatteryShort_E.Collection(),
                BatteryWeigh_E.Collection() + "\r"
            };
        }

        public void StatisticsCalc(StatisticsResult statistics)
        {
            if (statistics.ValidFlag)
            {
                AddTotal(statistics.Station);

                if (!statistics.Result)
                {
                    Total_All.AddNG();

                    StatisticsInfo info = new StatisticsInfo();
                    info.Date = statistics.Date;
                    info.Reason = statistics.NGReason;
                    info.BatteryCode = statistics.BatteryCode;
                    info.Remark = statistics.Remark;

                    switch (statistics.NGReason)
                    {
                        case NGReason_Battery.BatteryAlignNG_C:
                            Total_C.AddNG();
                            BatteryAlign_C.AddNG();
                            info.Count = BatteryAlign_C.NgNum;
                            break;
                        case NGReason_Battery.BatteryShortNG_C:
                            Total_C.AddNG();
                            BatteryShort_C.AddNG();
                            info.Count = BatteryShort_C.NgNum;
                            break;
                        case NGReason_Battery.BatteryWeighNG_C:
                            Total_C.AddNG();
                            BatteryWeigh_C.AddNG();
                            info.Count = BatteryWeigh_C.NgNum;
                            break;
                        case NGReason_Battery.BatteryAlignNG_D:
                            Total_D.AddNG();
                            BatteryAlign_D.AddNG();
                            info.Count = BatteryAlign_D.NgNum;
                            break;
                        case NGReason_Battery.BatteryShortNG_D:
                            Total_D.AddNG();
                            BatteryShort_D.AddNG();
                            info.Count = BatteryShort_D.NgNum;
                            break;
                        case NGReason_Battery.BatteryWeighNG_D:
                            Total_D.AddNG();
                            BatteryWeigh_D.AddNG();
                            info.Count = BatteryWeigh_D.NgNum;
                            break;
                        case NGReason_Battery.BatteryAlignNG_E:
                            Total_E.AddNG();
                            BatteryAlign_E.AddNG();
                            info.Count = BatteryAlign_E.NgNum;
                            break;
                        case NGReason_Battery.BatteryShortNG_E:
                            Total_E.AddNG();
                            BatteryShort_E.AddNG();
                            info.Count = BatteryShort_E.NgNum;
                            break;
                        case NGReason_Battery.BatteryWeighNG_E:
                            Total_E.AddNG();
                            BatteryWeigh_E.AddNG();
                            info.Count = BatteryWeigh_E.NgNum;
                            break;
                        default:
                            break;
                    }

                    if (info.Count > 0)
                        AddDetailsInfo(info);
                }
            }

            Calc();
        }

        public void Init(int days = 0)
        {
            Total_All.Init(days);
            Total_C.Init(days);
            BatteryAlign_C.Init(days);
            BatteryShort_C.Init(days);
            BatteryWeigh_C.Init(days);
            Total_D.Init(days);
            BatteryAlign_D.Init(days);
            BatteryShort_D.Init(days);
            BatteryWeigh_D.Init(days);
            Total_E.Init(days);
            BatteryAlign_E.Init(days);
            BatteryShort_E.Init(days);
            BatteryWeigh_E.Init(days);

            lock (saveLock)
            {
                Details.Clear();
            }
        }

        public void Clear()
        {
            Total_All.Clear();
            Total_C.Clear();
            BatteryAlign_C.Clear();
            BatteryShort_C.Clear();
            BatteryWeigh_C.Clear();
            Total_D.Clear();
            BatteryAlign_D.Clear();
            BatteryShort_D.Clear();
            BatteryWeigh_D.Clear();
            Total_E.Clear();
            BatteryAlign_E.Clear();
            BatteryShort_E.Clear();
            BatteryWeigh_E.Clear();

            lock (saveLock)
            {
                Details.Clear();
            }
        }

        public void Calc()
        {
            Total_All.Calc();
            Total_C.Calc();
            BatteryAlign_C.Calc();
            BatteryShort_C.Calc();
            BatteryWeigh_C.Calc();
            Total_D.Calc();
            BatteryAlign_D.Calc();
            BatteryShort_D.Calc();
            BatteryWeigh_D.Calc();
            Total_E.Calc();
            BatteryAlign_E.Calc();
            BatteryShort_E.Calc();
            BatteryWeigh_E.Calc();
        }

        public void AddTotal(string Station)
        {
            Total_All.AddTotal();

            if (Station == "C")
            {
                Total_C.AddTotal();
                BatteryAlign_C.AddTotal();
                BatteryShort_C.AddTotal();
                BatteryWeigh_C.AddTotal();
            }
            else if (Station == "D")
            {
                Total_D.AddTotal();
                BatteryAlign_D.AddTotal();
                BatteryShort_D.AddTotal();
                BatteryWeigh_D.AddTotal();
            }
            else if (Station == "E")
            {
                Total_E.AddTotal();
                BatteryAlign_E.AddTotal();
                BatteryShort_E.AddTotal();
                BatteryWeigh_E.AddTotal();
            }
        }

        public StatisticsInfo[] GetDetailsInfo()
        {
            lock (saveLock)
            {
                return Details.ToArray();
            }
        }

        public void AddDetailsInfo(StatisticsInfo info)
        {
            lock (saveLock)
            {
                Details.Add(info);
            }
        }
    }

    public class TransferDataKit
    {
        public virtual string[] GetValue()
        {
            return null;
        }

        public virtual string[] GetPartValue()
        {
            return null;
        }

        public virtual object[] GetObjValue()
        {
            return null;
        }

        public virtual void SetValue(params string[] value)
        {

        }

        public virtual string[] GetHeadTitle()
        {
            return null;
        }

        public virtual string GetFullPath()
        {
            return null;
        }

        public virtual void Init()
        {

        }
    }

    public class CodeReplaceDataKit : TransferDataKit
    {
        public DateTime dateTime;
        public string batteryCode;
        public string batteryNum;
        public string codeScanTime;
        public string[] materialCode;
        public string[] materialUseQty;
        public string[] materialUseUp;
        public string batteryNGType;
    }

    public class MesInterfaceLogDataKit : TransferDataKit
    {
        public DateTime dateTime;
        public string interfaceName;
        public string interfaceAddr;
        public string requestData;
        public string responseData;
        public bool result;
        public string elapsedTime;

        public MesInterfaceLogDataKit(string _interfaceName, string _interfaceAddr, string _requestData, string _responseData, bool _result, string _elapsedTime)
        {
            dateTime = DateTime.Now;
            interfaceName = _interfaceName;
            interfaceAddr = _interfaceAddr;
            requestData = _requestData;
            responseData = _responseData;
            result = _result;
            elapsedTime = _elapsedTime;
        }

        public override string GetFullPath()
        {
            string DateStr = dateTime.ToString("yyyy-MM-dd");
            if (PublicVar.Instance.Enable_AppendPrefixForDateFolder)
                DateStr = $"{PublicVar.Instance.MachineNo}_{PublicVar.Instance.AppName}_{PublicVar.Instance.LogDir}_{DateStr}";

            return PublicVar.Instance.GetRootPath() + $"{PublicVar.Instance.LogDir}\\{DateStr}\\" +
                   $"{PublicVar.Instance.MachineNo}_MES接口调用日志 {dateTime:yyyyMMdd}";
        }

        public override string[] GetHeadTitle()
        {
            return new string[] { "时间", "调用接口", "接口地址", "上传数据", "反馈数据", "调用结果", "耗时(ms)" };
        }

        public override string[] GetValue()
        {
            return new string[] { dateTime.ToString("HH:mm:ss"), interfaceName, interfaceAddr, requestData, responseData, result.ToString(), elapsedTime };
        }

        public override string[] GetPartValue()
        {
            return new string[] { dateTime.ToString("HH:mm:ss"), interfaceName, requestData, responseData, result.ToString(), elapsedTime };
        }

        public override object[] GetObjValue()
        {
            return new object[] { dateTime, true };
        }
    }

    public class TransferLogDataKit : TransferDataKit
    {
        public DateTime dateTime;
        public string dataSource;
        public string dataInfo;

        public TransferLogDataKit(string _dataSource, string _dataInfo)
        {
            dateTime = DateTime.Now;
            dataSource = _dataSource;
            dataInfo = _dataInfo;
        }

        public override string GetFullPath()
        {
            string DateStr = dateTime.ToString("yyyy-MM-dd");
            if (PublicVar.Instance.Enable_AppendPrefixForDateFolder)
                DateStr = $"{PublicVar.Instance.MachineNo}_{PublicVar.Instance.AppName}_{PublicVar.Instance.LogDir}_{DateStr}";

            return PublicVar.Instance.GetRootPath() + $"{PublicVar.Instance.LogDir}\\{DateStr}\\" +
                   $"{PublicVar.Instance.MachineNo}_传输日志_{dateTime.ToString("yyyyMMdd")}";
        }

        public override string[] GetHeadTitle()
        {
            return new string[] { "时间", "数据来源", "数据内容" };
        }

        public override string[] GetValue()
        {
            return new string[] { dateTime.ToString("HH:mm:ss"), dataSource, dataInfo };
        }

        public override object[] GetObjValue()
        {
            return new object[] { dateTime, true };
        }
    }

    public class TransferScanLogDataKit : TransferDataKit
    {
        public DateTime dateTime;
        public string scanType;
        public string scanCode;

        public TransferScanLogDataKit(string _scanType, string _scanCode)
        {
            dateTime = DateTime.Now;
            scanType = _scanType;
            scanCode = _scanCode;
        }

        public override string GetFullPath()
        {
            string DateStr = dateTime.ToString("yyyy-MM-dd");
            if (PublicVar.Instance.Enable_AppendPrefixForDateFolder)
                DateStr = $"{PublicVar.Instance.MachineNo}_{PublicVar.Instance.AppName}_{PublicVar.Instance.LogDir}_{DateStr}";

            return PublicVar.Instance.GetRootPath() + $"{PublicVar.Instance.LogDir}\\{DateStr}\\" +
                   $"{PublicVar.Instance.MachineNo}_扫码日志_{dateTime.ToString("yyyyMMdd")}";
        }

        public override string[] GetHeadTitle()
        {
            return new string[] { "时间", "扫码类型", "物料条码" };
        }

        public override string[] GetValue()
        {
            return new string[] { dateTime.ToString("HH:mm:ss:fff"), scanType, scanCode };
        }

        public override object[] GetObjValue()
        {
            return new object[] { dateTime, true };
        }
    }

    public class CycleLogDataKit : TransferDataKit
    {
        public DateTime dateTime;
        public bool newLine;

        public string stationName;
        public string cycleTime;

        public string connected;

        public CycleLogDataKit()
        {
            dateTime = DateTime.Now;
            newLine = true;

            stationName = "";
            cycleTime = "";
        }

        public CycleLogDataKit(string _stationName, string _cycleTime, string _connected)
        {
            dateTime = DateTime.Now;
            newLine = true;

            stationName = _stationName;
            cycleTime = _cycleTime;

            connected = _connected;
        }

        public override object[] GetObjValue()
        {
            return new object[] { dateTime, newLine };
        }

        public override string GetFullPath()
        {
            string DateStr = dateTime.ToString("yyyy-MM-dd");
            if (PublicVar.Instance.Enable_AppendPrefixForDateFolder)
                DateStr = $"{PublicVar.Instance.MachineNo}_{PublicVar.Instance.AppName}_周期记录_{DateStr}";

            return PublicVar.Instance.GetRootPath() + $"周期记录\\{DateStr}\\" +
                   $"{PublicVar.Instance.MachineNo}_CT交互_{dateTime.ToString("yyyyMMdd")}";
        }

        public override string[] GetHeadTitle()
        {
            return new string[] { "时间", "交互周期", "连接状态" };
        }

        public override string[] GetValue()
        {
            return new string[] { dateTime.ToString("HH:mm:ss:fff"), cycleTime, connected };
        }
    }

    public class AlarmInfoDataKit : TransferDataKit
    {
        public const int MSG_TYPE_SAVE = 1;
        public const int MSG_TYPE_INFO = 2;
        public const int MSG_TYPE_SHOW = 4;

        public const int MSG_LEVEL_INFO = 1;
        public const int MSG_LEVEL_ALARM = 2;
        public const int MSG_LEVEL_ERROR = 3;

        public const string MSG_LEVEL_NAME_INFO = "信息";
        public const string MSG_LEVEL_NAME_ALARM = "报警";
        public const string MSG_LEVEL_NAME_ERROR = "错误";

        public bool newLine = true;
        /// <summary>0001：保存日志，0010：显示消息：0100：弹框显示</summary>
        public int type;
        public DateTime time;
        /// <summary>0：信息 1：报警 2：错误</summary>
        public int level;
        public string describe;
        public string source;

        public override string[] GetValue()
        {
            string msgLevel;
            switch (level)
            {
                case MSG_LEVEL_INFO:
                    msgLevel = MSG_LEVEL_NAME_INFO;
                    break;
                case MSG_LEVEL_ALARM:
                    msgLevel = MSG_LEVEL_NAME_ALARM;
                    break;
                case MSG_LEVEL_ERROR:
                    msgLevel = MSG_LEVEL_NAME_ERROR;
                    break;
                default:
                    msgLevel = MSG_LEVEL_NAME_INFO;
                    break;
            }

            return new string[] { time.ToString("HH:mm:ss:fff"),
                                  msgLevel,
                                  describe,
                                  source};
        }

        public override string[] GetHeadTitle()
        {
            return new string[] { "时间", "类型", "描述", "来源" };
        }

        public override string GetFullPath()
        {
            return PublicVar.Instance.GetLogPath(time);
        }

        public AlarmInfoDataKit(int _type, int _level, string _describe, string _source)
        {
            type = _type;
            time = DateTime.Now;
            level = _level;
            describe = _describe;
            source = _source;
        }

        public AlarmInfoDataKit()
        {

        }
    }

    public class PingResult
    {
        public string IP { get; set; }

        public bool State { get; set; }

        public string ComputerName { get; set; }

        public long RoundtripTime { get; set; }

        public PingResult()
        {

        }

        public PingResult(string ip, bool state, string computerName, long time)
        {
            IP = ip;
            State = state;
            ComputerName = computerName;
            RoundtripTime = time;
        }

        public override string ToString()
        {
            return $"{IP}={State}={RoundtripTime}";
        }
    }
}
