using DataSet;
using Enity;
using MysqlMoudle;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace MesMoudle
{
    [Serializable]
    public class MesParam
    {
        private static MesParam _Instance = null;
        private static object _Lock = new object();

        /// <summary> 单例模式 </summary>
        public static MesParam Instance
        {
            get
            {
                if (_Instance == null)
                {
                    lock (_Lock)
                    {
                        if (_Instance == null)
                        {
                            _Instance = new MesParam();
                            _Instance = _Instance.LoadXml(PublicVar.Instance.GetConfigPath() + "MesParam\\MesParam.xml");

                            _Instance.ToolingUsageDict = new Dictionary<EScanType, bool>();
                            _Instance.ToolingUsageDict.Add(EScanType.AnoTabCut, !string.IsNullOrEmpty(_Instance.AnoTabCutCode));
                            _Instance.ToolingUsageDict.Add(EScanType.AnoElecCut, !string.IsNullOrEmpty(_Instance.AnoElecCutCode));
                            _Instance.ToolingUsageDict.Add(EScanType.CatTabCut, !string.IsNullOrEmpty(_Instance.CatTabCutCode));
                            _Instance.ToolingUsageDict.Add(EScanType.CatElecCut, !string.IsNullOrEmpty(_Instance.CatElecCutCode));
                            _Instance.ToolingUsageDict.Add(EScanType.C_SepaCut, !string.IsNullOrEmpty(_Instance.C_SepaCutCode));
                            _Instance.ToolingUsageDict.Add(EScanType.D_SepaCut, !string.IsNullOrEmpty(_Instance.D_SepaCutCode));
                            _Instance.ToolingUsageDict.Add(EScanType.E_SepaCut, !string.IsNullOrEmpty(_Instance.E_SepaCutCode));
                            _Instance.ToolingUsageDict.Add(EScanType.CodeTapeCut, !string.IsNullOrEmpty(_Instance.CodeTapeCutCode));

                            if (_Instance.BatteryNGTypeList.Count == 0)
                            {
                                _Instance.BatteryNGTypeList.Add((1, "RB2-N3050-D01", "电芯对齐度异常"));
                                _Instance.BatteryNGTypeList.Add((-1, "RB2-N3050-D01", "未获取Mes配方参数"));
                                _Instance.BatteryNGTypeList.Add((-2, "RB2-N3050-D01", "电芯对齐度数据长度与配方层数不符"));
                            }
                        }
                    }
                }

                return _Instance;
            }
        }

        private MesParam()
        {
            OnlineState = false;
            OfflineDataUploadFlag = false;

            MesServerAddr = "";
            UserLoginVerifyIAddr = "";
            ObtainProcessingInfoIAddr = "";
            MachStatusReportIAddr = "";
            MachAlarmReportIAddr = "";
            FeedingReportIAddr = "";
            UnloadReportIAddr = "";
            MachProcParamCollectIAddr = "";
            ComponentInstallationIAddr = "";
            ComponentRemovalIAddr = "";
            ToolingUsageIAddr = "";
            InboundCheckAndDataIAddr = "";
            OutboundCheckAndDataIAddr = "";

            MqAddress = "127.0.0.1";
            MqPort = 5672;
            MqUserID = "";
            MqPassword = "";
            ExchangeName = "";
            MqQueueName = "";

            UploadToolUsageTimeSpan = 60;
            ToolingUsageDict = new Dictionary<EScanType, bool>();
            ToolingUsageDict.Add(EScanType.AnoTabCut, false);
            ToolingUsageDict.Add(EScanType.AnoElecCut, false);
            ToolingUsageDict.Add(EScanType.CatTabCut, false);
            ToolingUsageDict.Add(EScanType.CatElecCut, false);
            ToolingUsageDict.Add(EScanType.C_SepaCut, false);
            ToolingUsageDict.Add(EScanType.D_SepaCut, false);
            ToolingUsageDict.Add(EScanType.E_SepaCut, false);
            ToolingUsageDict.Add(EScanType.CodeTapeCut, false);

            OperateName = "";

            AnoCoilCode = "";
            AnoCoil2Code = "";
            AnoOrderCode = "";
            CatCoilCode = "";
            CatCoil2Code = "";
            CatOrderCode = "";
            C_SepaCode = "";
            D_SepaCode = "";
            E_SepaCode = "";
            C_Sepa2Code = "";
            D_Sepa2Code = "";
            E_Sepa2Code = "";
            C_TapeCode = "";
            D_TapeCode = "";
            E_TapeCode = "";
            C_Tape2Code = "";
            D_Tape2Code = "";
            E_Tape2Code = "";
            AnoTabCutCode = "";
            AnoElecCutCode = "";
            CatTabCutCode = "";
            CatElecCutCode = "";
            C_SepaCutCode = "";
            D_SepaCutCode = "";
            E_SepaCutCode = "";
            CodeTapeCutCode = "";

            AnoCoilCodeOnlineFlag = false;
            AnoCoil2CodeOnlineFlag = false;
            CatCoilCodeOnlineFlag = false;
            CatCoil2CodeOnlineFlag = false;
            C_SepaCodeOnlineFlag = false;
            D_SepaCodeOnlineFlag = false;
            E_SepaCodeOnlineFlag = false;
            C_Sepa2CodeOnlineFlag = false;
            D_Sepa2CodeOnlineFlag = false;
            E_Sepa2CodeOnlineFlag = false;
            C_TapeCodeOnlineFlag = false;
            D_TapeCodeOnlineFlag = false;
            E_TapeCodeOnlineFlag = false;
            C_Tape2CodeOnlineFlag = false;
            D_Tape2CodeOnlineFlag = false;
            E_Tape2CodeOnlineFlag = false;
            AnoTabCutCodeOnlineFlag = false;
            AnoElecCutCodeOnlineFlag = false;
            CatTabCutCodeOnlineFlag = false;
            CatElecCutCodeOnlineFlag = false;
            C_SepaCutCodeOnlineFlag = false;
            D_SepaCutCodeOnlineFlag = false;
            E_SepaCutCodeOnlineFlag = false;
            CodeTapeCutCodeOnlineFlag = false;

            FactoryNo = "";
            LineName = "";
            MachineNo = "";
            WorkShopSection = "";
            OprSequenceNo = "";
            WipOrderNo = "";
            ProductionMode = 1;
            WipOrderNoList = new List<string>();

            StartIP = "192.168.3.131";
            EndIP = "192.168.3.171";
            IntranetInfoDataList = new List<IntranetInfoDataKit>();

            ShareFolderName = "share";
            NGFolderName = "-";

            UploadNGPictruePath = Application.StartupPath + "\\TempNGPictrue";
            UploadNGPictrue = false;

            EquipState = -1;
            UploadStateTimeSpan = 60;

            CodeReplaceLock = new object();
            CodeReplaceDataList = new List<CodeReplaceDataKit>();

            Mysqlinfo = new MysqlInfo();
            MysqlRootPath = @"D:\";
            MysqlPath = "";
            MysqldumpPath = "";
            Enable_MysqlBackup = false;
            MysqlBackupPath = @"E:\DatabaseBackup";
            MysqlBackupName = "MySQLBackUp";
            LastBackupTime = DateTime.Now.AddDays(-31);

            BatteryNGTypeList = new List<(int id, string NGCode, string NGInfo)>();
        }

        public bool OnlineState;
        public bool OfflineDataUploadFlag;

        public string MesServerAddr;
        public string UserLoginVerifyIAddr;
        public string ObtainProcessingInfoIAddr;
        public string MachStatusReportIAddr;
        public string MachAlarmReportIAddr;
        public string FeedingReportIAddr;
        public string UnloadReportIAddr;
        public string MachProcParamCollectIAddr;
        public string ComponentInstallationIAddr;
        public string ComponentRemovalIAddr;
        public string ToolingUsageIAddr;
        public string InboundCheckAndDataIAddr;
        public string OutboundCheckAndDataIAddr;

        public string MqAddress;
        public int MqPort;
        public string MqUserID;
        public string MqPassword;
        public string ExchangeName;
        public string MqQueueName;

        public double UploadToolUsageTimeSpan;
        [XmlIgnore]
        public Dictionary<EScanType, bool> ToolingUsageDict;

        public string OperateName;

        public string AnoCoilCode;
        public string AnoCoil2Code;
        public string AnoOrderCode;
        public string CatCoilCode;
        public string CatCoil2Code;
        public string CatOrderCode;
        public string C_SepaCode;
        public string D_SepaCode;
        public string E_SepaCode;
        public string C_Sepa2Code;
        public string D_Sepa2Code;
        public string E_Sepa2Code;
        public string C_TapeCode;
        public string D_TapeCode;
        public string E_TapeCode;
        public string C_Tape2Code;
        public string D_Tape2Code;
        public string E_Tape2Code;
        public string AnoTabCutCode;
        public string AnoElecCutCode;
        public string CatTabCutCode;
        public string CatElecCutCode;
        public string C_SepaCutCode;
        public string D_SepaCutCode;
        public string E_SepaCutCode;
        public string CodeTapeCutCode;

        public bool AnoCoilCodeOnlineFlag;
        public bool AnoCoil2CodeOnlineFlag;
        public bool CatCoilCodeOnlineFlag;
        public bool CatCoil2CodeOnlineFlag;
        public bool C_SepaCodeOnlineFlag;
        public bool D_SepaCodeOnlineFlag;
        public bool E_SepaCodeOnlineFlag;
        public bool C_Sepa2CodeOnlineFlag;
        public bool D_Sepa2CodeOnlineFlag;
        public bool E_Sepa2CodeOnlineFlag;
        public bool C_TapeCodeOnlineFlag;
        public bool D_TapeCodeOnlineFlag;
        public bool E_TapeCodeOnlineFlag;
        public bool C_Tape2CodeOnlineFlag;
        public bool D_Tape2CodeOnlineFlag;
        public bool E_Tape2CodeOnlineFlag;
        public bool AnoTabCutCodeOnlineFlag;
        public bool AnoElecCutCodeOnlineFlag;
        public bool CatTabCutCodeOnlineFlag;
        public bool CatElecCutCodeOnlineFlag;
        public bool C_SepaCutCodeOnlineFlag;
        public bool D_SepaCutCodeOnlineFlag;
        public bool E_SepaCutCodeOnlineFlag;
        public bool CodeTapeCutCodeOnlineFlag;

        public string FactoryNo;
        public string LineName;
        public string MachineNo;
        public string WorkShopSection;
        public string OprSequenceNo;
        public string WipOrderNo;
        public int ProductionMode;
        public List<string> WipOrderNoList;

        public string StartIP;
        public string EndIP;
        public List<IntranetInfoDataKit> IntranetInfoDataList;

        public string ShareFolderName;
        public string NGFolderName;

        public string UploadNGPictruePath;
        public bool UploadNGPictrue;

        public int EquipState;
        public double UploadStateTimeSpan;

        public object CodeReplaceLock;
        public List<CodeReplaceDataKit> CodeReplaceDataList;

        public MysqlInfo Mysqlinfo;
        public string MysqlRootPath;
        public string MysqlPath;
        public string MysqldumpPath;
        public bool Enable_MysqlBackup;
        public string MysqlBackupPath;
        public string MysqlBackupName;
        public DateTime LastBackupTime;

        public List<(int id, string NGCode, string NGInfo)> BatteryNGTypeList;

        public bool SaveParam()
        {
            return Instance.SaveXml(PublicVar.Instance.GetConfigPath() + "MesParam\\MesParam.xml");
        }

        public string GetOfflineDataPath()
        {
            return $"{PublicVar.Instance.GetRootPath()}离线数据\\";
        }

        public string GetInboundOfflinePath()
        {
            return $"{GetOfflineDataPath()}{DateTime.Now:yyyy-MM-dd}\\条码进站\\";
        }

        public string GetOutboundOfflinePath()
        {
            return $"{GetOfflineDataPath()}{DateTime.Now:yyyy-MM-dd}\\条码出站\\";
        }
    }
}
