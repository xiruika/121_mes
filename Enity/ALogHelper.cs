using DataSet;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace Enity
{
    public static class ALogHelper
    {
        private static LogHelper logHelper;
        private static AlarmInfoDataKit LogData;
        private static Queue<AlarmInfoDataKit> LogDataQueue;
        private static AutoResetEvent LogDataSaveEvent;
        private static object LogDataSaveLock;
        private static Thread LogDataSaveThread;
        private static object AlarmInfoDataLock;

        public static ObservableCollection<AlarmInfoDataKit> AlarmInfoDataList;
        public static event Action<AlarmInfoDataKit> AddAlarmInfoEvent = null;

        public static ObservableCollection<MesInterfaceLogDataKit> MesInterfaceLogDataList;
        public static event Action<MesInterfaceLogDataKit> AddMesInterfaceLogEvent = null;

        public static ObservableCollection<TransferLogDataKit> TransferLogDataList;
        public static event Action<TransferLogDataKit> AddTransferLogEvent = null;

        static ALogHelper()
        {
            logHelper = new LogHelper();

            LogData = new AlarmInfoDataKit();
            LogDataQueue = new Queue<AlarmInfoDataKit>();
            LogDataSaveEvent = new AutoResetEvent(false);
            LogDataSaveLock = new object();
            AlarmInfoDataLock = new object();

            AlarmInfoDataList = new ObservableCollection<AlarmInfoDataKit>();
            MesInterfaceLogDataList = new ObservableCollection<MesInterfaceLogDataKit>();
            TransferLogDataList = new ObservableCollection<TransferLogDataKit>();

            LogDataSaveThread = new Thread(new ThreadStart(LogDataSave)) { IsBackground = true };
            LogDataSaveThread.Start();
        }

        public static void ReceiveMesLogData(MesInterfaceLogDataKit mesInterfaceLogData)
        {
            AddMesInterfaceLogEvent?.Invoke(mesInterfaceLogData);

            lock (AlarmInfoDataLock)
            {
                if (MesInterfaceLogDataList.Count >= 300)
                    MesInterfaceLogDataList.RemoveAt(0);
                MesInterfaceLogDataList.Add(mesInterfaceLogData);
            }
        }

        public static void ReceiveLogData(TransferLogDataKit transferLogData)
        {
            AddTransferLogEvent?.Invoke(transferLogData);

            lock (AlarmInfoDataLock)
            {
                if (TransferLogDataList.Count >= 300)
                    TransferLogDataList.RemoveAt(0);
                TransferLogDataList.Add(transferLogData);
            }
        }

        public static void ReceiveLogData(int _type, int _level, string _describe, string _source)
        {
            lock (LogDataSaveLock)
            {
                AlarmInfoDataKit data = new AlarmInfoDataKit(_type, _level, _describe.Replace(',', '，'), _source);
                LogDataQueue.Enqueue(data);
            }
            LogDataSaveEvent.Set();

            if ((_type & AlarmInfoDataKit.MSG_TYPE_SHOW) != 0)
            {
                string logType = "";
                MessageBoxIcon icon = MessageBoxIcon.None;
                if (_level == AlarmInfoDataKit.MSG_LEVEL_INFO)
                {
                    logType = AlarmInfoDataKit.MSG_LEVEL_NAME_INFO;
                    icon = MessageBoxIcon.Information;
                }
                else if (_level == AlarmInfoDataKit.MSG_LEVEL_ALARM)
                {
                    logType = AlarmInfoDataKit.MSG_LEVEL_NAME_ALARM;
                    icon = MessageBoxIcon.Warning;
                }
                else if (_level == AlarmInfoDataKit.MSG_LEVEL_ERROR)
                {
                    logType = AlarmInfoDataKit.MSG_LEVEL_NAME_ERROR;
                    icon = MessageBoxIcon.Error;
                }

                MessageBox.Show(_describe, logType, MessageBoxButtons.OK, icon);
            }
        }

        public static void LogDataSave()
        {
            while (true)
            {
                LogDataSaveEvent.WaitOne();

                lock (LogDataSaveLock)
                {
                    if (LogDataQueue.Count == 0)
                        continue;

                    LogData = LogDataQueue.Dequeue();

                    if (LogDataQueue.Count > 0)
                        LogDataSaveEvent.Set();
                }

                if (LogData != null)
                    Execute();

                Thread.Sleep(10);
            }
        }

        public static void Execute()
        {
            if (PublicVar.Instance.IsSaveLog && (LogData.type & AlarmInfoDataKit.MSG_TYPE_SAVE) != 0)
            {
                string filePath = LogData.GetFullPath() + ".csv";
                logHelper.WriteToCSV(LogData.GetHeadTitle(), filePath, true, false, LogData.GetValue());
            }

            if ((LogData.type & AlarmInfoDataKit.MSG_TYPE_INFO) != 0)
            {
                AddAlarmInfoEvent?.Invoke(LogData);

                lock (AlarmInfoDataLock)
                {
                    if (AlarmInfoDataList.Count >= 500)
                        AlarmInfoDataList.RemoveAt(0);

                    AlarmInfoDataList.Add(LogData);
                }
            }
        }

        public static AlarmInfoDataKit[] GetAlarmInfoData()
        {
            lock (AlarmInfoDataLock)
            {
                return AlarmInfoDataList.ToArray();
            }
        }
    }
}
