using DataSet;
using Enity;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace LogModule
{
    public class Logger_Data
    {
        private bool IsAlive;
        private object ThreadLock;

        private LogHelper logHelper;

        private TransferDataKit TransferData;
        private Queue<TransferDataKit> TransferDataQueue;
        private Thread TransferDataSaveThread;
        private AutoResetEvent TransferDataSaveEvent;
        private object TransferDataSaveLock;

        public Logger_Data(bool isOpenThread = true)
        {
            logHelper = new LogHelper();

            TransferData = new TransferDataKit();
            TransferDataQueue = new Queue<TransferDataKit>();
            TransferDataSaveEvent = new AutoResetEvent(false);
            TransferDataSaveLock = new object();

            ThreadLock = new object();
            if (isOpenThread) StartThread();
        }

        public void ReceiveTransferData(TransferDataKit data)
        {
            if (PublicVar.Instance.IsSaveData)
            {
                lock (TransferDataSaveLock)
                {
                    TransferDataQueue.Enqueue(data);
                }
                TransferDataSaveEvent.Set();
            }
        }

        private void TransferDataSave()
        {
            while (IsAlive)
            {
                TransferDataSaveEvent.WaitOne();

                lock (TransferDataSaveLock)
                {
                    if (TransferDataQueue.Count == 0)
                        continue;

                    TransferData = TransferDataQueue.Dequeue();

                    if (TransferDataQueue.Count > 0)
                        TransferDataSaveEvent.Set();
                }

                if (TransferData != null)
                {
                    bool newLine = true;
                    object[] obj = TransferData.GetObjValue();
                    if (obj != null && obj.Length >= 2)
                    {
                        DateTime dateTime = (DateTime)obj[0];
                        newLine = (bool)obj[1];
                    }

                    string filePath = TransferData.GetFullPath() + ".csv";
                    logHelper.WriteToCSV(TransferData.GetHeadTitle(), filePath, newLine, false, TransferData.GetValue());
                }

                Thread.Sleep(10);
            }
        }

        public void StartThread()
        {
            lock (ThreadLock)
            {
                if (!IsAlive || TransferDataSaveThread == null || !TransferDataSaveThread.IsAlive)
                {
                    IsAlive = true;
                    TransferDataSaveThread = new Thread(new ThreadStart(TransferDataSave)) { IsBackground = true };
                    TransferDataSaveThread.Start();
                }
            }
        }

        public void CloesThread()
        {
            lock (ThreadLock)
            {
                if (IsAlive) IsAlive = false;
            }
        }
    }
}
