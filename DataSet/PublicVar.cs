using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DataSet
{
    [Serializable]
    public class PublicVar
    {
        private static PublicVar _Instance = null;
        private static object _Lock = new object();

        /// <summary> 单例模式 </summary>
        public static PublicVar Instance
        {
            get
            {
                if (_Instance == null)
                {
                    lock (_Lock)
                    {
                        if (_Instance == null)
                        {
                            _Instance = new PublicVar();
                        }
                    }
                }

                return _Instance;
            }
        }

        private PublicVar()
        {
            AppName = "MES数据";

            DriveInfo[] drives = DriveInfo.GetDrives();
            if (drives.Any(x => x.Name == "D:\\"))
                SaveRootPath = "D:\\";
            else
                SaveRootPath = Path.GetPathRoot(Application.StartupPath);

            ConfigPath = Application.StartupPath + "\\SysConfig";
            LogDir = "日志记录";
            DataDir = "设备数据";
            TempDataDir = "TempDataDir";

            IsSaveData = true;
            IsSaveLog = true;
            IsDelTempBatteryData = false;

            CycleTime = 250;
            Enable_CycleLog = false;

            Enable_ObtainParam = false;

            MachineNo = "CY102_01#";

            DayOrNigntIndex = 0;
            DayShift = "7:30:00";
            NightShift = "19:30:00";

            Enable_AppendPrefixForDateFolder = false;

            ScanType = EScanType.None;
            ScanTime = DateTime.Now;

            VerifyFlag = false;
            VerifyAccount = "";
        }

        public string AppName;

        [RWFlag]
        public string SaveRootPath;
        public string ConfigPath;
        public string LogDir;
        public string DataDir;
        public string TempDataDir;

        [RWFlag]
        public bool IsSaveData;
        [RWFlag]
        public bool IsSaveLog;
        [RWFlag]
        public bool IsDelTempBatteryData;

        [RWFlag]
        public int CycleTime;
        [RWFlag]
        public bool Enable_CycleLog;

        [RWFlag]
        public bool Enable_ObtainParam;

        [RWFlag]
        public string MachineNo;

        public int DayOrNigntIndex;
        [RWFlag]
        public string DayShift;
        [RWFlag]
        public string NightShift;

        [RWFlag]
        public bool Enable_AppendPrefixForDateFolder;

        public EScanType ScanType;
        public DateTime ScanTime;

        public bool VerifyFlag;
        public string VerifyAccount;

        public string GetRootPath()
        {
            return $"{SaveRootPath}{AppName}\\";
        }

        public string GetLogPath(DateTime dateTime)
        {
            string DateStr = dateTime.ToString("yyyy-MM-dd");
            if (Enable_AppendPrefixForDateFolder)
                DateStr = $"{MachineNo}_{AppName}_{LogDir}_{DateStr}";

            string path = $"{SaveRootPath}{AppName}\\{LogDir}\\{DateStr}\\" +
                          $"{MachineNo}_系统日志_{dateTime.ToString("yyyyMMdd")}";

            FileInfo fi = new FileInfo(path);
            if (!fi.Directory.Exists)
                fi.Directory.Create();

            return path;
        }

        public string GetConfigPath()
        {
            string path = $"{ConfigPath}\\";

            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);

            return path;
        }
    }
}
