using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing.Printing;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using DataSet;
using Enity;
using LogModule;
using MesMoudle;
using MYSocket;
using PLC;
using static System.Windows.Forms.AxHost;
using static DataSet.ParamSet_Mes;

namespace ComModule
{
    [EndportType(EEndPortType.Mes, "端口主要用于Mes流程的交互")]
    [Serializable]
    public class EndPort_Mes : EndPort
    {
        public EndPort_Mes(string portName) : base(portName)
        {
            loopWatch = new Stopwatch();
            reconnectWatch = new Stopwatch();

            reconnnectTimes = 0;
            reconnectLogFrequency = 50;

            reconnnectInterval = 200;

            loopTimes = 0;
            loopElapsed = 0;
            loopLogFrequency = 10;
            logThreadFlag = false;

            ExecuteUnitQueue = new Queue<(ComUnit, string, string[])>();
            ExecuteUnitLock = new object();
        }

        ~EndPort_Mes()
        {
            Close();
        }

        private Stopwatch loopWatch;
        private Stopwatch reconnectWatch;

        private int reconnnectTimes = 0;
        private int reconnectLogFrequency = 50;

        private int reconnnectInterval = 200;
        private int loopPeriod => PublicVar.Instance.CycleTime;

        private int loopTimes = 0;
        private double loopElapsed = 0;
        private int loopLogFrequency = 10;
        private bool logThreadFlag = false;

        private (ComUnit, string, string[]) ExecuteUnitData;
        private Queue<(ComUnit, string, string[])> ExecuteUnitQueue;
        private object ExecuteUnitLock;

        public override void AddExecuteUnit((ComUnit, string, string[]) unitData)
        {
            lock (ExecuteUnitLock)
            {
                ExecuteUnitQueue.Enqueue(unitData);
            }
        }

        protected override void Execute()
        {
            while (IsAlive)
            {
                try
                {
                    if (Client == null) return;

                    loopWatch.Restart();

                    #region 通讯状态重连功能

                    if (Connected)
                    {
                        ConnectedState();

                        if (!Connected)
                        {
                            OnConnectedEvent();
                        }
                    }
                    else
                    {
                        if (!reconnectWatch.IsRunning || reconnectWatch.ElapsedMilliseconds > reconnnectInterval)
                        {
                            Reconnect();

                            reconnnectTimes++;

                            if (Connected)
                            {
                                reconnectWatch.Reset();
                                reconnnectTimes = 0;

                                OnReconnectEvent();
                            }
                            else
                            {
                                reconnectWatch.Restart();
                                if (reconnnectTimes % reconnectLogFrequency == 0)
                                {
                                    OnAlarmCallback(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                                    AlarmInfoDataKit.MSG_LEVEL_ALARM,
                                                    CurName + $"重连失败({reconnnectTimes}次)！", CurName);
                                }
                            }
                        }
                    }

                    #endregion

                    if (Connected)
                    {
                        lock (_SafeLock)
                        {
                            for (int i = 0; i < ComUnits.Count; i++)
                            {
                                if (!IsAlive) return;//及时停止执行
                                ComUnits[i].Execute();
                            }
                        }

                        #region 通讯单元反馈功能

                        lock (ExecuteUnitLock)
                        {
                            if (ExecuteUnitQueue.Count > 0)
                            {
                                do
                                {
                                    ExecuteUnitData = ExecuteUnitQueue.Dequeue();

                                    if (ExecuteUnitData.Item1 != null)
                                    {
                                        lock (_SafeLock)
                                        {
                                            if (!IsAlive) return;//及时停止执行
                                            ExecuteUnitData.Item1.Write(ExecuteUnitData.Item2, ExecuteUnitData.Item3);
                                        }
                                    }
                                } while (ExecuteUnitQueue.Count > 0);
                            }
                        }

                        #endregion
                    }

                    loopWatch.Stop();

                    #region 循环周期日志记录

                    if (PublicVar.Instance.Enable_CycleLog)
                    {
                        loopTimes++;
                        loopElapsed += loopWatch.ElapsedMilliseconds;

                        if (loopTimes == loopLogFrequency)
                        {
                            if (!logThreadFlag)
                            {
                                Logger.Log.StartThread();
                                logThreadFlag = true;
                            }

                            double time = loopElapsed / loopTimes;

                            loopTimes = 0;
                            loopElapsed = 0;
                            Logger.Log.ReceiveTransferData(new CycleLogDataKit(CurName, time.ToString(), Connected ? "OK" : "NG"));
                        }
                    }
                    //else
                    //{
                    //    if (logThreadFlag)
                    //    {
                    //        Logger.Log.CloesThread();
                    //        logThreadFlag = false;
                    //    }
                    //}

                    #endregion

                    #region 循环周期时间控制

                    int sleepTime = loopPeriod - (int)loopWatch.ElapsedMilliseconds;
                    if (sleepTime >= 0)
                    {
                        Thread.Sleep(sleepTime);
                    }

                    #endregion
                }
                catch (Exception ex)
                {
                    string source;
                    int index = ex.StackTrace.IndexOf("\r");
                    if (index != -1)
                        source = ex.StackTrace.Substring(0, index);
                    else
                        source = ex.StackTrace;

                    OnAlarmCallback(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                    AlarmInfoDataKit.MSG_LEVEL_ERROR,
                                    ex.Message + ":" + source,
                                    CurName);
                }
            }
        }
    }
}
