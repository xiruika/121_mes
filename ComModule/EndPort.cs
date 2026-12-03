using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing.Printing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using DataSet;
using Enity;
using MYSocket;
using PLC;

namespace ComModule
{
    public abstract class EndPort
    {
        public static event Action ConnectedEvent = null;

        public static event Action ReconnectEvent = null;

        public static void OnConnectedEvent()
        {
            ConnectedEvent?.Invoke();
        }

        public static void OnReconnectEvent()
        {
            ReconnectEvent?.Invoke();
        }

        public event OrderInfoDataReceivedHandler ReceivedOrderInfoEvent = null;
        public event ScanSignalReceivedHandler ReceivedScanSignalEvent = null;
        public event UnloadSignalReceivedHandler ReceivedUnloadSignalEvent = null;
        public event InstallCodeReceivedHandler ReceivedInstallCodeEvent = null;

        public string CurName;

        public string FileName;

        public BaseCom Client;

        public EthernetStruct PLCInfo;

        public List<ComUnit> ComUnits;

        protected Thread MonitorThread;

        public bool IsAlive;

        public bool Connected;

        protected object _SafeLock = new object();

        protected string PathIP = PublicVar.Instance.GetConfigPath() + "PLC\\PLCCom.ini";

        protected string PathAddr;

        public EndPort(string portName)
        {
            CurName = portName;
            FileName = portName;
            IsAlive = true;

            PLCInfo = new EthernetStruct();
            PLCInfo.Init();

            PathAddr = PublicVar.Instance.GetConfigPath() + "PLC\\" + PLCInfo.PlcType.ToString() + "\\AddrTable_" + CurName + ".dat";
            ComUnits = new List<ComUnit>();
        }

        /// <summary>
        /// 开始启动监控线程
        /// </summary>
        public virtual void ThreadStart()
        {
            if (MonitorThread == null || !MonitorThread.IsAlive)
            {
                MonitorThread = new Thread(Monitor);
                MonitorThread.IsBackground = true;
                MonitorThread.Start();
            }
        }

        /// <summary>
        /// 注册需要需要执行的功能
        /// </summary>
        /// <param name="func">实现执行功能接口的具体实现</param>
        public virtual bool RegisterComUnit(bool startThread, bool refresh = true, params ComUnit[] func)
        {
            bool ret = false;
            try
            {
                if (Connected)
                {
                    lock (_SafeLock)
                    {
                        ret = Register(startThread, refresh, func);
                    }
                }
                else
                {
                    ret = Register(startThread, refresh, func);
                }

                if (ComUnits.Count > 0 && startThread)
                    ThreadStart();

            }
            catch (Exception)
            {

            }

            return ret;
        }

        private bool Register(bool startThread, bool refresh, params ComUnit[] func)
        {
            bool ret = true;

            if (refresh)
                ComUnits.Clear();

            foreach (var item in func)
            {
                string error = "";
                if (item != null && !ComUnits.Contains(item))
                {
                    item.EndPort = this;
                    ComUnits.Add(item);
                }
                else
                {
                    error = $"{item.CurName}已被添加";
                }

                if (!string.IsNullOrEmpty(error))
                {
                    OnAlarmCallback(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO | AlarmInfoDataKit.MSG_TYPE_SHOW,
                                    AlarmInfoDataKit.MSG_LEVEL_ALARM,
                                    error,
                                    CurName);

                    ret = false;
                }
            }

            return ret;
        }

        public virtual bool UnRegisterComUnit(int index)
        {
            bool ret = false;
            try
            {
                lock (_SafeLock)
                {
                    if (index >= 0 && index < ComUnits.Count)
                    {
                        ComUnits.RemoveAt(index);
                    }
                }

                ret = true;
            }
            catch (Exception)
            {
            }

            return ret;
        }

        public virtual bool UnRegisterAll()
        {
            lock (_SafeLock)
            {
                ComUnits.Clear();
            }

            return true;
        }

        private void Monitor()
        {
            Execute();
        }

        protected virtual void Execute()
        {

        }

        public virtual bool Connect()
        {
            bool ret = false;

            try
            {
                if (Client == null)
                {
                    Client = BaseCom.CreateInstance(CurName, PLCInfo);
                    Client.MessageCallBackEvent += MessagecallbackEvent;
                }
                else
                {
                    if (!Connected)
                        Client.Close();
                }

                if (!Connected)
                    Connected = Client.Connect();

                ThreadStart();

                ret = Connected;
            }
            catch (Exception)
            {

            }

            return ret;
        }

        public virtual void Reconnect()
        {
            lock (_SafeLock)
            {
                Connected = IsAlive && (Client?.Reconnect() ?? false);
            }

            if (Connected)
            {
                OnAlarmCallback(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                AlarmInfoDataKit.MSG_LEVEL_INFO,
                                CurName + "重连成功！", CurName);
            }
        }

        public virtual void ConnectedState()
        {
            lock (_SafeLock)
            {
                Connected = IsAlive && (Client?.Connected ?? false);
            }

            if (!Connected)
            {
                OnAlarmCallback(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                AlarmInfoDataKit.MSG_LEVEL_ALARM,
                                CurName + "断开连接！", CurName);
            }
        }

        public virtual bool Close()
        {
            bool ret = false;

            try
            {
                IsAlive = false;

                lock (_SafeLock)
                {
                    Client?.Close();
                    Client = null;
                }

                ret = true;
            }
            catch (Exception ex)
            {

            }

            return ret;
        }

        protected void MessagecallbackEvent(object sender, MessageCallBackEventArgs e)
        {
            OnAlarmCallback(e.type, e.level, e.describe, e.source);
        }

        protected void OnAlarmCallback(int type, int level, string describe, string source)
        {
            ALogHelper.ReceiveLogData(type, level, describe, source);
        }

        public void SetPath(string fileName)
        {
            FileName = fileName;
            PathAddr = PublicVar.Instance.GetConfigPath() + "PLC\\" + PLCInfo.PlcType.ToString() + "\\ComUnit_" + FileName + ".dat";
        }

        public void ReceiveDevOrderInfo(OrderInfoDataKit orderInfoData)
        {
            ReceivedOrderInfoEvent?.Invoke(orderInfoData);
        }

        public void ReceiveScanSignal(ScanSignalDataKit scanSignalData)
        {
            ReceivedScanSignalEvent?.Invoke(scanSignalData);
        }

        public void ReceiveUnloadSignal(EquipUnloadDataKit equipUnloadData)
        {
            ReceivedUnloadSignalEvent?.Invoke(equipUnloadData);
        }

        public void ReceiveInstallCode(InstallCodeDataKit installCodeData)
        {
            ReceivedInstallCodeEvent?.Invoke(installCodeData);
        }

        public virtual void AddExecuteUnit((ComUnit, string, string[]) unitData)
        {

        }

        public virtual bool Load()
        {
            bool ret = false;

            try
            {
                PLCInfo = PLCInfo.LoadIni(PathIP, nameof(PLCInfo) + "_" + FileName);
                PathAddr = PublicVar.Instance.GetConfigPath() + "PLC\\" + PLCInfo.PlcType.ToString() + "\\ComUnit_" + FileName + ".dat";

                ComUnits = ComUnits.LoadBinary(PathAddr);
                foreach (var item in ComUnits)
                {
                    item.EndPort = this;
                }

                ret = true;
            }
            catch (Exception ex)
            {
                OnAlarmCallback(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                AlarmInfoDataKit.MSG_LEVEL_ALARM,
                                ex.Message,
                                CurName);
            }

            return ret;
        }

        public virtual bool Save()
        {
            bool ret = true;

            try
            {
                ret = PLCInfo.SaveIni(PathIP, nameof(PLCInfo) + "_" + FileName) && ret;
                ret = ComUnits.SaveBinary(PathAddr) && ret;
            }
            catch (Exception ex)
            {
                OnAlarmCallback(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                AlarmInfoDataKit.MSG_LEVEL_ALARM,
                                ex.Message,
                                CurName);
            }

            return ret;
        }
    }
}
