using ComModule;
using DataSet;
using Enity;
using LoginModule;
using LogModule;
using MESAPP.Properties;
using MesMoudle;
using MYSocket;
using MysqlMoudle;
using MySqlX.XDevAPI.Common;
using MySqlX.XDevAPI.Relational;
using Newtonsoft.Json;
using PLC;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using static System.Collections.Specialized.BitVector32;
using static System.Runtime.CompilerServices.RuntimeHelpers;
using static System.Windows.Forms.AxHost;

namespace MESAPP
{
    public partial class MainForm : CustomControl.CustomForm
    {
        private bool IsAlive = true;
        private Thread MonitorThread, MesMonitorThread, UploadPictrueThread;
        private int TriggerID = 0;

        private string NetPath;
        private SocketServer SocketServer;
        private NetInfo ServerNet;

        private MesInterface MesClient;
        private MysqlModule MysqlClient;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                this.TopMost = false;

                AnoOutboundDataDictKeys = AnoOutboundDataDict.Keys.ToArray();
                AnoOutboundDataDictVals = AnoOutboundDataDict.Values.ToArray();
                CatOutboundDataDictKeys = CatOutboundDataDict.Keys.ToArray();
                CatOutboundDataDictVals = CatOutboundDataDict.Values.ToArray();

                AnoMachProcDataDictKeys = AnoMachProcDataDict.Keys.ToArray();
                AnoMachProcDataDictVals = AnoMachProcDataDict.Values.ToArray();
                CatMachProcDataDictKeys = CatMachProcDataDict.Keys.ToArray();
                CatMachProcDataDictVals = CatMachProcDataDict.Values.ToArray();

                PublicVar.Instance.LoadIni(PublicVar.Instance.GetConfigPath() + "SysParam\\SysParam.ini", "SysParam", true);
                PublicVar.Instance.SaveIni(PublicVar.Instance.GetConfigPath() + "SysParam\\SysParam.ini", "SysParam", true);

                ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                          AlarmInfoDataKit.MSG_LEVEL_INFO,
                                          "MES服务器启动开始！", Text);

                UpdateMesParam();
                Thread.Sleep(100);

                StatisticsLock = new object();
                StatisticsEvent = new AutoResetEvent(false);
                StatisticsQueue = new Queue<StatisticsResult>();
                ResultStatisticsData = new StatisticsResult();

                StatisticsData_Battery = new StatisticsDataKit_Battery[3];
                string[] DayOrNight = new string[] { "总计", "白班", "夜班" };

                for (int i = 0; i < StatisticsData_Battery.Length; i++)
                    StatisticsData_Battery[i] = new StatisticsDataKit_Battery("电芯产量统计", DayOrNight[i]);

                for (int i = 0; i < StatisticsData_Battery.Length; i++)
                {
                    StatisticsData_Battery[i] = StatisticsData_Battery[i].LoadXml(StatisticsData_Battery[i].GetXMLPath());
                }

                StatisticsThread = new Thread(new ThreadStart(StatisticsFunc)) { IsBackground = true };
                StatisticsThread.Start();

                cb_DayOrNignt.SelectedIndex = 0;
                StatisticsDetailsLock = new object();

                NavigatorEnable();

                #region 饼状图
                string[] x = new string[] { "出站OK", "电芯NG", "短路NG", "称重NG", "测厚NG", "扫码NG" };
                double[] y = new double[] { 598, 298, 145, 123, 214, 56 };
                string[] z = new string[] { "", "", "" };

                //图例样式
                //Legend legend2 = new Legend("#VALX");
                //legend2.Title = "图例";
                //legend2.TitleBackColor = Color.Transparent;
                //legend2.BackColor = Color.Transparent;
                //legend2.TitleForeColor = Color.Blue;
                //legend2.TitleFont = new Font("微软雅黑", 10f, FontStyle.Regular);
                //legend2.Font = new Font("微软雅黑", 8f, FontStyle.Regular);
                //legend2.ForeColor = Color.Red;

                //chart1.Series[0].XValueType = ChartValueType.String;  //设置X轴上的值类型
                //chart1.Series[0].Label = "#VAL";                //设置显示X Y的值    
                //chart1.Series[0].LabelForeColor = Color.Blue;
                chart1.Series[0].ToolTip = "#VALX:#VAL(个)";     //鼠标移动到对应点显示数值

                //chart1.Series[0].Color = Color.Lime;
                //chart1.Series[0].LegendText = legend2.Name;
                //chart1.Series[0].IsValueShownAsLabel = true;
                //chart1.Series[0].LabelForeColor = Color.Blue;
                //chart1.Series[0].CustomProperties = "DrawingStyle = Cylinder";
                //chart1.Series[0].CustomProperties = "PieLabelStyle = Outside";
                //chart1.Legends.Add(legend2);
                chart1.Legends[0].Position.Auto = true;
                chart1.Series[0].IsValueShownAsLabel = true;
                //是否显示图例
                chart1.Series[0].IsVisibleInLegend = true;
                chart1.Series[0].ShadowOffset = 0;

                //饼图折线
                chart1.Series[0]["PieLineColor"] = "Red";
                //绑定数据
                chart1.Series[0].Points.DataBindXY(x, y);
                //chart1.Series[0].Points[0].Color = Color.Red;
                //绑定颜色
                chart1.Series[0].Palette = ChartColorPalette.BrightPastel;

                chart1.Titles[0].Text = $"出站总计：{y.Sum()}";
                #endregion

                TabPage[] tabPages = new TabPage[] { tabPage4, tabPage5, tabPage3, tabPage6, tabPage7, tabPage8, tabPage9, tabPage10, tp_ErrorSet, tp_UserManage };

                for (int i = 0; i < tabPages.Length; i++)
                {
                    if (tabControl3.Contains(tabPages[i]))
                        tabControl3.Controls.Remove(tabPages[i]);
                }

                LimitManager.LimitChangedEvent += UpdateLoginStatus;

                LoginHelper.Instance.LoadUserInfo();
                LoginHelper.Instance.SaveUserInfo(true);

                UpdateLoginStatus();

                ALogHelper.AddTransferLogEvent += AddTransferLog;
                ALogHelper.AddMesInterfaceLogEvent += AddMesInterfaceLog;

                NetPath = PublicVar.Instance.GetConfigPath() + "ServerNet.xml";

                ServerNet = new NetInfo();
                ServerNet = ServerNet.LoadXml(NetPath);

                tb_ServerIP.Text = ServerNet.NetIP.ToString();
                tb_ServerPort.Text = ServerNet.NetPort.ToString();

                if (StartServer())
                {
                    btn_StartServer.Text = "关闭服务器";
                    pb_ServerState.Image = Resources.yuan_green;
                }
                else
                {
                    btn_StartServer.Text = "开启服务器";
                    pb_ServerState.Image = Resources.yuan_red;
                }

                Initialize_Com();
                UpdateComUnit();

                contextMenuStripComState.Items.Clear();
                for (int i = 0; i < ComEndPortList.Count; i++)
                {
                    contextMenuStripComState.Items.Add(ComEndPortList[i].CurName);
                }

                UpdateMesState();

                //MysqlClient = new MysqlModule(MesParam.Instance.Mysqlinfo);
                //MysqlClient.Connect();

                MonitorThread = new Thread(MonitorFunc);
                MonitorThread.IsBackground = true;
                MonitorThread.Start();
            }
            catch (Exception ex)
            {
                string message = ex.Message;
                ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                          AlarmInfoDataKit.MSG_LEVEL_ALARM,
                                          "MES服务器启动异常：" + message, Text);
            }
            finally
            {
                ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                          AlarmInfoDataKit.MSG_LEVEL_INFO,
                                          "MES服务器启动完成！", Text);
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                          AlarmInfoDataKit.MSG_LEVEL_INFO,
                                          "MES服务器关闭开始！", Text);

                IsAlive = false;
                isKillDisplay = true;

                StatisticsEvent.Set();
                StatisticsDisplayEvent.Set();

                for (int i = 0; i < StatisticsData_Battery.Length; i++)
                    StatisticsData_Battery[i].SaveXml(StatisticsData_Battery[i].GetXMLPath());

                if (MonitorThread != null && MonitorThread.IsAlive)
                    MonitorThread.Abort();

                if (MesMonitorThread != null && MesMonitorThread.IsAlive)
                    MesMonitorThread.Abort();

                if (OfflineDataUploadThread != null && OfflineDataUploadThread.IsAlive)
                    OfflineDataUploadThread.Abort();

                if (UploadPictrueThread != null && UploadPictrueThread.IsAlive)
                    UploadPictrueThread.Abort();

                if (SocketServer != null)
                    SocketServer.Close();
            }
            catch { }
            finally
            {
                ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                          AlarmInfoDataKit.MSG_LEVEL_INFO,
                                          "MES服务器关闭完成！", Text);
            }
        }

        private void MainForm_Shown(object sender, EventArgs e)
        {
            this.Hide();
        }

        #region 通讯单元操作
        private ComModule_General ComModule_General;
        private EndPort ComEndPort_Signal;
        private EndPort ComEndPort_Mes;
        private List<EndPort> ComEndPortList;
        private ComUnit_AcqSignal[] SignalUnitArr;
        private ComUnit_ScanSignal[] ScanUnitArr;
        private ComUnit_CompInstall[] CompUnitArr;
        private ComUnit_LimitVerify[] LimitUnitArr;
        private ComUnit_ObtainProcPar[] ObtainUnitArr;
        private ComUnit_UnloadReport UnloadReportUnit;
        private ComUnit_CompRemoval CompRemovalUnit;
        private ComUnit_CodeReplace CodeReplaceUnit;

        private List<ComUnit> comUnitList;

        private void Initialize_Com()
        {
            ComEndPortList = new List<EndPort>();
            comUnitList = new List<ComUnit>();

            ComModule_General = new ComModule_General("通讯模块");
            ComEndPort_Signal = ComModule_General.RegisterEndPort(EEndPortType.Signal, "信号读取端口");
            ComEndPort_Signal?.SetPath("Com_Signal");
            ComEndPort_Signal?.Load();
            ComEndPortList.Add(ComEndPort_Signal);

            ComEndPort_Mes = ComModule_General.RegisterEndPort(EEndPortType.Mes, "MES流程端口");
            ComEndPort_Mes?.SetPath("Com_Mes");
            ComEndPort_Mes?.Load();
            ComEndPortList.Add(ComEndPort_Mes);

            for (int i = 0; i < ComEndPortList.Count; i++)
            {
                ComEndPortList[i].Connect();
                ComEndPortList[i].ReceivedOrderInfoEvent += ReceiveDevOrderInfo;
                ComEndPortList[i].ReceivedScanSignalEvent += ReceiveScanSignal;
                ComEndPortList[i].ReceivedUnloadSignalEvent += ReceiveUnloadSignal;
                ComEndPortList[i].ReceivedInstallCodeEvent += ReceiveInstallCode;
            }

            OrderInfoQueue = new Queue<OrderInfoDataKit>();
            OrderInfoEvent = new AutoResetEvent(false);
            OrderInfoLock = new object();

            ScanSignalDataList = new List<ScanSignalDataKit>();
            ScanCodeDataList = new List<ScanCodeDataKit>();
            ScanSignalLock = new object();

            OrderInfoMonitorThread = new Thread(OrderInfoMonitor);
            OrderInfoMonitorThread.IsBackground = true;
            OrderInfoMonitorThread.Start();
        }

        private void UpdateComUnit()
        {
            //将通讯端口中信号读取的单元提取出来
            SignalUnitArr = ComEndPort_Signal.ComUnits.Where(x => x.GetType() == typeof(ComUnit_AcqSignal))
                                                      .Select(x => (ComUnit_AcqSignal)x).ToArray();

            //将通讯端口中扫码信号的单元提取出来
            ScanUnitArr = ComEndPort_Signal.ComUnits.Where(x => x.GetType() == typeof(ComUnit_ScanSignal))
                                                    .Select(x => (ComUnit_ScanSignal)x).ToArray();

            //将通讯端口中扫码信号的单元提取出来
            CompUnitArr = ComEndPort_Signal.ComUnits.Where(x => x.GetType() == typeof(ComUnit_CompInstall))
                                                    .Select(x => (ComUnit_CompInstall)x).ToArray();

            //将通讯端口中权限校验的单元提取出来
            LimitUnitArr = ComEndPort_Signal.ComUnits.Where(x => x.GetType() == typeof(ComUnit_LimitVerify))
                                                     .Select(x => (ComUnit_LimitVerify)x).ToArray();

            //将通讯端口中设备参数下发的单元提取出来
            ObtainUnitArr = ComEndPort_Signal.ComUnits.Where(x => x.GetType() == typeof(ComUnit_ObtainProcPar))
                                                      .Select(x => (ComUnit_ObtainProcPar)x).ToArray();

            UnloadReportUnit = (ComUnit_UnloadReport)ComEndPort_Signal.ComUnits.Where(x => x.GetType() == typeof(ComUnit_UnloadReport)).FirstOrDefault();
            CompRemovalUnit = (ComUnit_CompRemoval)ComEndPort_Signal.ComUnits.Where(x => x.GetType() == typeof(ComUnit_CompRemoval)).FirstOrDefault();
            CodeReplaceUnit = (ComUnit_CodeReplace)ComEndPort_Mes.ComUnits.Where(x => x.GetType() == typeof(ComUnit_CodeReplace)).FirstOrDefault();

            comUnitList.Clear();
            using (MemoryStream ms = new MemoryStream())
            {
                BinaryFormatter bf = new BinaryFormatter();

                ms.SetLength(0);
                bf.Serialize(ms, SignalUnitArr);
                ms.Position = 0;
                ComUnit[] comUnit1 = (ComUnit[])bf.Deserialize(ms);
                comUnitList.AddRange(comUnit1);

                ms.SetLength(0);
                bf.Serialize(ms, ScanUnitArr);
                ms.Position = 0;
                ComUnit[] comUnit2 = (ComUnit[])bf.Deserialize(ms);
                comUnitList.AddRange(comUnit2);

                ms.SetLength(0);
                bf.Serialize(ms, CompUnitArr);
                ms.Position = 0;
                ComUnit[] comUnit3 = (ComUnit[])bf.Deserialize(ms);
                comUnitList.AddRange(comUnit3);
            }

            //通讯执行单元列表显示
            Invoke((EventHandler)delegate
            {
                treeView_SelectFunc.Nodes.Clear();
                for (int i = 0; i < comUnitList.Count; i++)
                {
                    TreeNode node = new TreeNode();
                    node.Text = comUnitList[i].CurName;
                    node.Tag = comUnitList[i];

                    treeView_SelectFunc.Nodes.Add(node);
                }

                if (treeView_SelectFunc.Nodes.Count > 0)
                    treeView_SelectFunc.SelectedNode = treeView_SelectFunc.Nodes[0];
                else
                    pg_AddrInfo.SelectedObject = null;
            });
        }

        private OrderInfoDataKit OrderInfoData;
        private Queue<OrderInfoDataKit> OrderInfoQueue;
        private Thread OrderInfoMonitorThread;
        private AutoResetEvent OrderInfoEvent;
        private object OrderInfoLock;
        private void ReceiveDevOrderInfo(OrderInfoDataKit orderInfoData)
        {
            lock (OrderInfoLock)
            {
                OrderInfoQueue.Enqueue(orderInfoData);
            }

            OrderInfoEvent.Set();
        }

        private List<ScanSignalDataKit> ScanSignalDataList;
        private List<ScanCodeDataKit> ScanCodeDataList;
        private object ScanSignalLock;
        private void ReceiveScanSignal(ScanSignalDataKit scanSignalData)
        {
            lock (ScanSignalLock)
            {
                ScanSignalDataList.Add(scanSignalData);
            }
        }

        private List<EquipUnloadDataKit> EquipUnloadDataList = new List<EquipUnloadDataKit>();
        private object UnloadSignalLock = new object();
        private void ReceiveUnloadSignal(EquipUnloadDataKit equipUnloadData)
        {
            lock (UnloadSignalLock)
            {
                EquipUnloadDataList.Add(equipUnloadData);
            }
        }

        private List<InstallCodeDataKit> InstallCodeDataList = new List<InstallCodeDataKit>();
        private object InstallCodeLock = new object();
        private void ReceiveInstallCode(InstallCodeDataKit installCodeData)
        {
            lock (InstallCodeLock)
            {
                InstallCodeDataList.Add(installCodeData);
            }
        }

        private void OrderInfoMonitor()
        {
            while (IsAlive)
            {
                try
                {
                    OrderInfoEvent.WaitOne();

                    lock (OrderInfoLock)
                    {
                        if (OrderInfoQueue.Count == 0)
                            continue;

                        OrderInfoData = OrderInfoQueue.Dequeue();

                        if (OrderInfoQueue.Count > 0)
                            OrderInfoEvent.Set();
                    }

                    if (OrderInfoData != null)
                        SendOrderInfo(OrderInfoData);
                }
                catch (Exception ex)
                {
                    string message = ex.Message;
                    ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                              AlarmInfoDataKit.MSG_LEVEL_ALARM,
                                              "服务器发送命令异常：" + message, Text);
                }
            }
        }

        private void AddTransferLog(TransferLogDataKit transferLogData)
        {
            UpdateDataGridView(this.dataGridView1, transferLogData.GetValue());
        }

        private void AddMesInterfaceLog(MesInterfaceLogDataKit mesInterfaceLogData)
        {
            UpdateDataGridView(this.dataGridView2, mesInterfaceLogData.GetPartValue());
        }
        #endregion

        #region 监控线程
        public double ScanTimeOut = 30.0;
        public CodeReplaceDataKit CodeReplaceData;
        public bool CodeReplacingFlag = false;
        private void MonitorFunc()
        {
            bool ComConnected = false;
            DateTime BackupTime = DateTime.Now;

            DateTime SaveStatisticsTime = DateTime.Now;
            bool DayFlag = true;
            bool NightFlag = true;

            while (IsAlive)
            {
                try
                {
                    #region PLC连接状态
                    bool comFlag = !ComEndPortList.Select(x => x.Connected).Any(x => x == false);
                    if (ComConnected != comFlag)
                    {
                        ComConnected = comFlag;

                        if (ComConnected)
                            ts_ComState.Image = Resources.charulianjie;
                        else
                            ts_ComState.Image = Resources.quxiaolianjie;
                    }
                    #endregion

                    #region 扫码处理流程
                    if (ScanSignalDataList.Count > 0 || ScanCodeDataList.Count > 0)
                    {
                        lock (ScanSignalLock)
                        {
                            //过滤超时的扫码信号单元
                            if (ScanSignalDataList.Count > 0)
                            {
                                for (int i = 0; i < ScanSignalDataList.Count; i++)
                                {
                                    if ((DateTime.Now - ScanSignalDataList[i].Time).TotalSeconds > ScanTimeOut)
                                    {
                                        if (ScanSignalDataList[i].ScanType < EScanType.None)
                                        {
                                            ComUnit_CompInstall comUnit_Comp = CompUnitArr.Where(x => x.DeviceID == ScanSignalDataList[i].DeviceID &&
                                                                                                      x.ScanType == ScanSignalDataList[i].ScanType).FirstOrDefault();

                                            //超时的扫码单元给PLC发送NG结果
                                            if (comUnit_Comp != null)
                                                ComEndPort_Signal.AddExecuteUnit((comUnit_Comp, "3", new string[0]));
                                        }
                                        else
                                        {
                                            ComUnit_ScanSignal comUnit_Scan = ScanUnitArr.Where(x => x.DeviceID == ScanSignalDataList[i].DeviceID &&
                                                                                                     x.ScanType == ScanSignalDataList[i].ScanType).FirstOrDefault();

                                            //超时的扫码单元给PLC发送NG结果
                                            if (comUnit_Scan != null)
                                                ComEndPort_Signal.AddExecuteUnit((comUnit_Scan, "3", new string[0]));
                                        }

                                        ScanSignalDataList[i].ValidFlag = false;
                                    }
                                }

                                ScanSignalDataList = ScanSignalDataList.Where(x => x.ValidFlag).ToList();
                            }

                            //过滤超时的条码数据
                            if (ScanCodeDataList.Count > 0)
                                ScanCodeDataList = ScanCodeDataList.Where(x => (DateTime.Now - x.Time).TotalSeconds < ScanTimeOut).ToList();

                            if (ScanSignalDataList.Count > 0 && ScanCodeDataList.Count > 0)
                            {
                                for (int i = 0; i < ScanSignalDataList.Count; i++)
                                {
                                    ScanCodeDataKit[] ScanCodeDataArr = ScanCodeDataList.Where(x => x.DeviceID == ScanSignalDataList[i].DeviceID).ToArray();

                                    if (ScanCodeDataArr.Length > 0)
                                    {
                                        //挑选出时间排序最早的条码数据
                                        ScanCodeDataKit ScanCodeData = ScanCodeDataArr.OrderBy(x => x.Time).FirstOrDefault();

                                        if (ScanCodeData == null) continue;

                                        bool findResult = false;
                                        int codeLength = -1;
                                        if (ScanSignalDataList[i].ScanType < EScanType.None)
                                        {
                                            ComUnit_CompInstall comUnit_Comp = CompUnitArr.Where(x => x.DeviceID == ScanSignalDataList[i].DeviceID &&
                                                                                                      x.ScanType == ScanSignalDataList[i].ScanType).FirstOrDefault();

                                            if (comUnit_Comp != null)
                                            {
                                                findResult = true;
                                                codeLength = comUnit_Comp.CodeLength;
                                            }
                                        }
                                        else
                                        {
                                            ComUnit_ScanSignal comUnit_Scan = ScanUnitArr.Where(x => x.DeviceID == ScanSignalDataList[i].DeviceID &&
                                                                                                     x.ScanType == ScanSignalDataList[i].ScanType).FirstOrDefault();

                                            if (comUnit_Scan != null)
                                            {
                                                findResult = true;
                                                codeLength = comUnit_Scan.CodeLength;
                                            }
                                        }

                                        if (findResult)
                                        {
                                            //判断条码长度是否满足要求，不满足则直接移除
                                            if (ScanCodeData.CodeData.Length < codeLength)
                                            {
                                                ScanCodeDataList.Remove(ScanCodeData);
                                                continue;
                                            }

                                            if (ScanSignalDataList[i].ScanType > EScanType.None)
                                            {
                                                char endChar = ScanCodeData.CodeData[ScanCodeData.CodeData.Length - 1];

                                                if (ScanSignalDataList[i].ScanType == EScanType.AnoOrder ||
                                                    ScanSignalDataList[i].ScanType == EScanType.CatOrder)
                                                {
                                                    //判断正/负极工单号是否以字母结尾
                                                    if (!char.IsLetter(endChar))
                                                    {
                                                        ScanCodeDataList.Remove(ScanCodeData);
                                                        continue;
                                                    }
                                                }
                                                else
                                                {
                                                    //判断物料条码是否以数字结尾
                                                    if (!char.IsDigit(endChar))
                                                    {
                                                        ScanCodeDataList.Remove(ScanCodeData);
                                                        continue;
                                                    }
                                                }
                                            }

                                            switch (ScanSignalDataList[i].ScanType)
                                            {
                                                case EScanType.AnoCoil:
                                                    {
                                                        if (tb_AnoCoil.Text != ScanCodeData.CodeData)
                                                            Invoke((EventHandler)delegate { tb_AnoCoil.Text = ScanCodeData.CodeData; });

                                                        tb_Code_TextChanged(tb_AnoCoil, null);
                                                    }
                                                    break;
                                                case EScanType.AnoCoil2:
                                                    {
                                                        if (tb_AnoCoil2.Text != ScanCodeData.CodeData)
                                                            Invoke((EventHandler)delegate { tb_AnoCoil2.Text = ScanCodeData.CodeData; });

                                                        tb_Code_TextChanged(tb_AnoCoil2, null);
                                                    }
                                                    break;
                                                case EScanType.AnoOrder:
                                                    {
                                                        if (tb_AnoOrder.Text != ScanCodeData.CodeData)
                                                            Invoke((EventHandler)delegate { tb_AnoOrder.Text = ScanCodeData.CodeData; });

                                                        tb_Code_TextChanged(tb_AnoOrder, null);
                                                    }
                                                    break;
                                                case EScanType.CatCoil:
                                                    {
                                                        if (tb_CatCoil.Text != ScanCodeData.CodeData)
                                                            Invoke((EventHandler)delegate { tb_CatCoil.Text = ScanCodeData.CodeData; });

                                                        tb_Code_TextChanged(tb_CatCoil, null);
                                                    }
                                                    break;
                                                case EScanType.CatCoil2:
                                                    {
                                                        if (tb_CatCoil2.Text != ScanCodeData.CodeData)
                                                            Invoke((EventHandler)delegate { tb_CatCoil2.Text = ScanCodeData.CodeData; });

                                                        tb_Code_TextChanged(tb_CatCoil2, null);
                                                    }
                                                    break;
                                                case EScanType.CatOrder:
                                                    {
                                                        if (tb_CatOrder.Text != ScanCodeData.CodeData)
                                                            Invoke((EventHandler)delegate { tb_CatOrder.Text = ScanCodeData.CodeData; });

                                                        tb_Code_TextChanged(tb_CatOrder, null);
                                                    }
                                                    break;
                                                case EScanType.C_Sepa:
                                                    {
                                                        if (tb_C_Sepa.Text != ScanCodeData.CodeData)
                                                            Invoke((EventHandler)delegate { tb_C_Sepa.Text = ScanCodeData.CodeData; });

                                                        tb_Code_TextChanged(tb_C_Sepa, null);
                                                    }
                                                    break;
                                                case EScanType.D_Sepa:
                                                    {
                                                        if (tb_D_Sepa.Text != ScanCodeData.CodeData)
                                                            Invoke((EventHandler)delegate { tb_D_Sepa.Text = ScanCodeData.CodeData; });

                                                        tb_Code_TextChanged(tb_D_Sepa, null);
                                                    }
                                                    break;
                                                case EScanType.E_Sepa:
                                                    {
                                                        if (tb_E_Sepa.Text != ScanCodeData.CodeData)
                                                            Invoke((EventHandler)delegate { tb_E_Sepa.Text = ScanCodeData.CodeData; });

                                                        tb_Code_TextChanged(tb_E_Sepa, null);
                                                    }
                                                    break;
                                                case EScanType.C_Sepa2:
                                                    {
                                                        if (tb_C_Sepa2.Text != ScanCodeData.CodeData)
                                                            Invoke((EventHandler)delegate { tb_C_Sepa2.Text = ScanCodeData.CodeData; });

                                                        tb_Code_TextChanged(tb_C_Sepa2, null);
                                                    }
                                                    break;
                                                case EScanType.D_Sepa2:
                                                    {
                                                        if (tb_D_Sepa2.Text != ScanCodeData.CodeData)
                                                            Invoke((EventHandler)delegate { tb_D_Sepa2.Text = ScanCodeData.CodeData; });

                                                        tb_Code_TextChanged(tb_D_Sepa2, null);
                                                    }
                                                    break;
                                                case EScanType.E_Sepa2:
                                                    {
                                                        if (tb_E_Sepa2.Text != ScanCodeData.CodeData)
                                                            Invoke((EventHandler)delegate { tb_E_Sepa2.Text = ScanCodeData.CodeData; });

                                                        tb_Code_TextChanged(tb_E_Sepa2, null);
                                                    }
                                                    break;
                                                case EScanType.C_Tape:
                                                    {
                                                        if (tb_C_Tape.Text != ScanCodeData.CodeData)
                                                            Invoke((EventHandler)delegate { tb_C_Tape.Text = ScanCodeData.CodeData; });

                                                        tb_Code_TextChanged(tb_C_Tape, null);
                                                    }
                                                    break;
                                                case EScanType.C_Tape2:
                                                    {
                                                        if (tb_C_Tape2.Text != ScanCodeData.CodeData)
                                                            Invoke((EventHandler)delegate { tb_C_Tape2.Text = ScanCodeData.CodeData; });

                                                        tb_Code_TextChanged(tb_C_Tape2, null);
                                                    }
                                                    break;
                                                case EScanType.D_Tape:
                                                    {
                                                        if (tb_D_Tape.Text != ScanCodeData.CodeData)
                                                            Invoke((EventHandler)delegate { tb_D_Tape.Text = ScanCodeData.CodeData; });

                                                        tb_Code_TextChanged(tb_D_Tape, null);
                                                    }
                                                    break;
                                                case EScanType.D_Tape2:
                                                    {
                                                        if (tb_D_Tape2.Text != ScanCodeData.CodeData)
                                                            Invoke((EventHandler)delegate { tb_D_Tape2.Text = ScanCodeData.CodeData; });

                                                        tb_Code_TextChanged(tb_D_Tape2, null);
                                                    }
                                                    break;
                                                case EScanType.E_Tape:
                                                    {
                                                        if (tb_E_Tape.Text != ScanCodeData.CodeData)
                                                            Invoke((EventHandler)delegate { tb_E_Tape.Text = ScanCodeData.CodeData; });

                                                        tb_Code_TextChanged(tb_E_Tape, null);
                                                    }
                                                    break;
                                                case EScanType.E_Tape2:
                                                    {
                                                        if (tb_E_Tape2.Text != ScanCodeData.CodeData)
                                                            Invoke((EventHandler)delegate { tb_E_Tape2.Text = ScanCodeData.CodeData; });

                                                        tb_Code_TextChanged(tb_E_Tape2, null);
                                                    }
                                                    break;
                                                case EScanType.AnoTabCut:
                                                    {
                                                        if (tb_AnoTabCut.Text != ScanCodeData.CodeData)
                                                            Invoke((EventHandler)delegate { tb_AnoTabCut.Text = ScanCodeData.CodeData; });

                                                        tb_Code_TextChanged(tb_AnoTabCut, null);
                                                    }
                                                    break;
                                                case EScanType.AnoElecCut:
                                                    {
                                                        if (tb_AnoElecCut.Text != ScanCodeData.CodeData)
                                                            Invoke((EventHandler)delegate { tb_AnoElecCut.Text = ScanCodeData.CodeData; });

                                                        tb_Code_TextChanged(tb_AnoElecCut, null);
                                                    }
                                                    break;
                                                case EScanType.CatTabCut:
                                                    {
                                                        if (tb_CatTabCut.Text != ScanCodeData.CodeData)
                                                            Invoke((EventHandler)delegate { tb_CatTabCut.Text = ScanCodeData.CodeData; });

                                                        tb_Code_TextChanged(tb_CatTabCut, null);
                                                    }
                                                    break;
                                                case EScanType.CatElecCut:
                                                    {
                                                        if (tb_CatElecCut.Text != ScanCodeData.CodeData)
                                                            Invoke((EventHandler)delegate { tb_CatElecCut.Text = ScanCodeData.CodeData; });

                                                        tb_Code_TextChanged(tb_CatElecCut, null);
                                                    }
                                                    break;
                                                case EScanType.C_SepaCut:
                                                    {
                                                        if (tb_C_SepaCut.Text != ScanCodeData.CodeData)
                                                            Invoke((EventHandler)delegate { tb_C_SepaCut.Text = ScanCodeData.CodeData; });

                                                        tb_Code_TextChanged(tb_C_SepaCut, null);
                                                    }
                                                    break;
                                                case EScanType.D_SepaCut:
                                                    {
                                                        if (tb_D_SepaCut.Text != ScanCodeData.CodeData)
                                                            Invoke((EventHandler)delegate { tb_D_SepaCut.Text = ScanCodeData.CodeData; });

                                                        tb_Code_TextChanged(tb_D_SepaCut, null);
                                                    }
                                                    break;
                                                case EScanType.E_SepaCut:
                                                    {
                                                        if (tb_E_SepaCut.Text != ScanCodeData.CodeData)
                                                            Invoke((EventHandler)delegate { tb_E_SepaCut.Text = ScanCodeData.CodeData; });

                                                        tb_Code_TextChanged(tb_E_SepaCut, null);
                                                    }
                                                    break;
                                                case EScanType.CodeTapeCut:
                                                    {
                                                        if (tb_CodeTapeCut.Text != ScanCodeData.CodeData)
                                                            Invoke((EventHandler)delegate { tb_CodeTapeCut.Text = ScanCodeData.CodeData; });

                                                        tb_Code_TextChanged(tb_CodeTapeCut, null);
                                                    }
                                                    break;
                                                default:
                                                    break;
                                            }

                                            //ComEndPort_Signal.AddExecuteUnit((comUnit_Scan, ScanCodeData.Result, ScanCodeData.CodeData));
                                        }

                                        ScanCodeDataList.Remove(ScanCodeData);
                                        ScanSignalDataList[i].ValidFlag = false;
                                    }
                                }

                                ScanSignalDataList = ScanSignalDataList.Where(x => x.ValidFlag).ToList();
                            }
                        }
                    }
                    #endregion

                    #region 电芯条码替换
                    if (!CodeReplacingFlag && MesParam.Instance.CodeReplaceDataList.Count > 0)
                    {
                        CodeReplacingFlag = true;

                        lock (MesParam.Instance.CodeReplaceLock)
                        {
                            CodeReplaceData = MesParam.Instance.CodeReplaceDataList.First();
                            MesParam.Instance.CodeReplaceDataList.RemoveAt(0);
                            MesParam.Instance.SaveParam();
                        }

                        if (CodeReplaceData != null)
                        {
                            Thread thread = new Thread(ReplaceColumnValue);
                            thread.IsBackground = true;
                            thread.Start();
                        }
                    }
                    #endregion

                    #region 员工权限校验
                    if (PublicVar.Instance.VerifyFlag)
                    {
                        PublicVar.Instance.VerifyFlag = false;

                        bool verifyResult = true;
                        string userLimit = "";
                        string userName = "";

                        UserLoginVerifyDataKit userLoginVerifyData = new UserLoginVerifyDataKit();
                        userLoginVerifyData.eventType = "E";
                        userLoginVerifyData.factoryNo = MesParam.Instance.FactoryNo;
                        userLoginVerifyData.workShopSection = MesParam.Instance.WorkShopSection;
                        userLoginVerifyData.lineName = MesParam.Instance.LineName;
                        userLoginVerifyData.transId = MesClient.GetMesTransId();
                        userLoginVerifyData.eventTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        userLoginVerifyData.eventUser = string.IsNullOrEmpty(MesParam.Instance.OperateName) ?
                                                        MesParam.Instance.MachineNo : MesParam.Instance.OperateName;
                        userLoginVerifyData.machineNo = MesParam.Instance.MachineNo;
                        userLoginVerifyData.checkType = "C";
                        userLoginVerifyData.userId = PublicVar.Instance.VerifyAccount;
                        userLoginVerifyData.productionMode = MesParam.Instance.ProductionMode.ToString();

                        LoginVerifyResponseDataKit mesResponse;
                        if (MesParam.Instance.OnlineState)
                        {
                            mesResponse = MesClient.UserLoginVerify(userLoginVerifyData);

                            if (mesResponse != null && mesResponse.resultCode == "0")
                            {
                                userLimit = mesResponse.privilegeLevel;
                                userName = userLoginVerifyData.userId;
                            }
                        }
                        else
                        {
                            mesResponse = new LoginVerifyResponseDataKit();

                            List<string> cols = new List<string>();
                            List<object> vals = new List<object>();

                            if (!string.IsNullOrEmpty(PublicVar.Instance.VerifyAccount))
                            {
                                cols.Add("用户名");
                                vals.Add(PublicVar.Instance.VerifyAccount);
                            }

                            if (MysqlClient != null && MysqlClient.Connected())
                            {
                                List<object[]> selectData = new List<object[]>();
                                bool ret = MysqlClient.SelectData("userinfotable", ref selectData, null,
                                                                   cols.Count > 0 ? cols.ToArray() : null,
                                                                   vals.Count > 0 ? vals.ToArray() : null);
                                if (ret && selectData.Count > 0)
                                {
                                    if (selectData[0].Length >= 7 && selectData[0][4].ToString() == "刷卡登录")
                                    {
                                        if (LoginHelper.Instance.UserLimitDict.ContainsKey(selectData[0][3].ToString()))
                                        {
                                            mesResponse.resultCode = "0";

                                            userLimit = LoginHelper.Instance.UserLimitDict[selectData[0][3].ToString()].ToString();
                                            userName = selectData[0][6].ToString();
                                        }
                                        else
                                            mesResponse.resultCode = "1";
                                    }
                                    else
                                        mesResponse.resultCode = "1";
                                }
                                else
                                    mesResponse.resultCode = "1";
                            }
                            else
                            {
                                mesResponse.resultCode = "1";
                                mesResponse.resultMsg = "Mysql未连接";
                            }
                        }

                        if (mesResponse == null || mesResponse.resultCode != "0")
                            verifyResult = false;
                        else if (MesParam.Instance.ProductionMode == 3)
                        {
                            userLimit = "E";
                            ExtraLoginHelper.Instance.User = byte.Parse(userLimit);
                            Invoke((EventHandler)delegate { tb_userIdShow.Text = userLoginVerifyData.userId; });
                            MesParam.Instance.OperateName = userLoginVerifyData.userId;
                            MesParam.Instance.SaveParam();
                        }
                        else
                        {
                            ExtraLoginHelper.Instance.User = byte.Parse(userLimit);
                            Invoke((EventHandler)delegate { tb_userIdShow.Text = userLoginVerifyData.userId; });
                            MesParam.Instance.OperateName = userLoginVerifyData.userId;
                            MesParam.Instance.SaveParam();
                        }

                        if (LimitUnitArr != null && LimitUnitArr.Length > 0)
                        {
                            for (int i = 0; i < LimitUnitArr.Length; i++)
                                ComEndPort_Signal.AddExecuteUnit((LimitUnitArr[i], verifyResult ? "1" : "2", new string[] { userLimit, userName }));
                        }
                    }
                    #endregion

                    #region 数据库自动备份
                    if (MesParam.Instance.Enable_MysqlBackup && MysqlBackuped && (DateTime.Now - BackupTime).TotalMinutes > 1)
                    {
                        BackupTime = DateTime.Now;
                        DateTime today = DateTime.Today;
                        if (MesParam.Instance.LastBackupTime.Date != today.Date)
                        {
                            //判断当天是否为当月最后一天
                            bool isLastDayOfMonth = today.Day == DateTime.DaysInMonth(today.Year, today.Month);
                            if (isLastDayOfMonth)
                            {
                                if (DateTime.Now.TimeOfDay > new TimeSpan(23, 59, 0))
                                {
                                    MysqlBackuped = false;

                                    Thread thread = new Thread(MysqlBackupFunc);
                                    thread.IsBackground = true;
                                    thread.Start();
                                }
                            }
                            else
                            {
                                //若上一次保存不是本月并且上一次保存不是月末最后一天则表示上次未保存成功
                                int LastMonthDays = DateTime.DaysInMonth(MesParam.Instance.LastBackupTime.Year,
                                                                         MesParam.Instance.LastBackupTime.Month);
                                if (MesParam.Instance.LastBackupTime.Month != today.Month &&
                                    MesParam.Instance.LastBackupTime.Day != LastMonthDays)
                                {
                                    MysqlBackuped = false;

                                    Thread thread = new Thread(MysqlBackupFunc);
                                    thread.IsBackground = true;
                                    thread.Start();
                                }
                            }
                        }
                    }
                    #endregion

                    #region 读写统计数据
                    TimeSpan CurrentShif = DateTime.Now.TimeOfDay;
                    if (CurrentShif >= DateTime.Parse(PublicVar.Instance.DayShift).TimeOfDay &&
                        CurrentShif <= DateTime.Parse(PublicVar.Instance.NightShift).TimeOfDay)
                    {
                        if (DayFlag)
                        {
                            DayFlag = false;
                            NightFlag = true;
                            PublicVar.Instance.DayOrNigntIndex = 1;

                            //判断一下统计数据日期是否与当前日期一致，如果不一致则开始新的统计
                            string CurrentDate = DateTime.Now.ToString("yyyy-MM-dd");
                            if (StatisticsData_Battery[0].Total_All.Date != CurrentDate)
                            {
                                for (int i = 0; i < StatisticsData_Battery.Length; i++)
                                    StatisticsData_Battery[i].Init();
                            }
                        }
                    }
                    else
                    {
                        if (NightFlag)
                        {
                            NightFlag = false;
                            DayFlag = true;
                            PublicVar.Instance.DayOrNigntIndex = 2;

                            //主要用来避免白班或连续几天未生产，同时在晚班任意时刻启动软件时的情况
                            double days = (DateTime.Now.Date - DateTime.Parse(StatisticsData_Battery[0].Total_All.Date)).TotalDays;
                            int interval = 1;
                            if (CurrentShif < DateTime.Parse(PublicVar.Instance.DayShift).TimeOfDay)
                                interval = 2;
                            if (days >= interval)
                            {
                                //如果凌晨开启软件，初始化的日期应该-1天
                                int dayInterval = 0;
                                if (CurrentShif < DateTime.Parse(PublicVar.Instance.DayShift).TimeOfDay)
                                    dayInterval = -1;

                                for (int i = 0; i < StatisticsData_Battery.Length; i++)
                                    StatisticsData_Battery[i].Init(dayInterval);
                            }
                        }
                    }

                    //每隔1分钟保存一次统计数据
                    if ((DateTime.Now - SaveStatisticsTime).TotalMinutes > 1)
                    {
                        SaveStatisticsTime = DateTime.Now;

                        for (int i = 0; i < StatisticsData_Battery.Length; i++)
                            StatisticsData_Battery[i].SaveXml(StatisticsData_Battery[i].GetXMLPath());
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

                    ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                              AlarmInfoDataKit.MSG_LEVEL_ERROR,
                                              ex.Message + ":" + source,
                                              source);
                }

                Thread.Sleep(200);
            }
        }

        #region MES参数编码
        private Dictionary<string, string> AnoOutboundDataDict = new Dictionary<string, string>()
        {
            { "极性判定", "C3050-011" },
            { "极卷张力(N)", "C3050-012" },
            { "送料长度", "C3050-013" },
            { "切刀次数", "C3050-014" },
            { "极片尾宽", "C3050-016" },
            { "极片右高", "C3050-017" },
            { "极耳头宽", "C3050-018" },
            { "极耳高度", "C3050-019" },
            { "极耳长肩宽", "C3050-020" },
            { "正面除尘风速(m/s)", "C3050-021" },
            { "正面离子风电压(V)", "C3050-022" },
            { "反面除尘风速(m/s)", "C3050-023" },
            { "反面离子风电压(V)", "C3050-024" },
            { "隔膜张力(N)", "C3050-038" },
            { "叠片台除尘风速(m/s)", "C3050-039" },
            { "离子风电压(V)", "C3050-040" },
            { "正/负极Og(左上角-上间距)", "C3050-041" },
            { "正/负极Og(左上角-左间距)", "C3050-042" },
            { "正/负极Og(右上角-上间距)", "C3050-043" },
            { "正/负极Og(右上角-右间距)", "C3050-044" },
            { "正/负极Og(左下角-下间距)", "C3050-045" },
            { "正/负极Og(左下角-左间距)", "C3050-046" },
            { "正/负极Og(右下角-下间距)", "C3050-047" },
            { "正/负极Og(右下角-右间距)", "C3050-048" }
        };

        private Dictionary<string, string> CatOutboundDataDict = new Dictionary<string, string>()
        {
            { "极性判定", "C3050-011" },
            { "极卷张力(N)", "C3050-025" },
            { "送料长度", "C3050-026" },
            { "切刀次数", "C3050-027" },
            { "极片尾宽", "C3050-029" },
            { "极片左高", "C3050-030" },
            { "极耳头宽", "C3050-031" },
            { "极耳高度", "C3050-032" },
            { "极耳长肩宽", "C3050-033" },
            { "正面除尘风速(m/s)", "C3050-034" },
            { "正面离子风电压(V)", "C3050-035" },
            { "反面除尘风速(m/s)", "C3050-036" },
            { "反面离子风电压(V)", "C3050-037" },
            { "隔膜张力(N)", "C3050-038" },
            { "叠片台除尘风速(m/s)", "C3050-039" },
            { "离子风电压(V)", "C3050-040" },
            { "负/隔膜Og(左上角-上间距)", "C3050-049" },
            { "负/隔膜Og(左上角-左间距)", "C3050-050" },
            { "负/隔膜Og(右上角-上间距)", "C3050-051" },
            { "负/隔膜Og(右上角-右间距)", "C3050-052" },
            { "负/隔膜Og(左下角-下间距)", "C3050-053" },
            { "负/隔膜Og(左下角-左间距)", "C3050-054" },
            { "负/隔膜Og(右下角-下间距)", "C3050-055" },
            { "负/隔膜Og(右下角-右间距)", "C3050-056" }
        };

        private string[] AnoOutboundDataDictKeys, AnoOutboundDataDictVals;
        private string[] CatOutboundDataDictKeys, CatOutboundDataDictVals;

        private Dictionary<string, string> AnoMachProcDataDict = new Dictionary<string, string>()
        {
            { "正面除尘风速(m/s)", "C3050-021" },
            { "正面离子风电压(V)", "C3050-022" },
            { "反面除尘风速(m/s)", "C3050-023" },
            { "反面离子风电压(V)", "C3050-024" },
        };

        private Dictionary<string, string> CatMachProcDataDict = new Dictionary<string, string>()
        {
            { "正面除尘风速(m/s)", "C3050-034" },
            { "正面离子风电压(V)", "C3050-035" },
            { "反面除尘风速(m/s)", "C3050-036" },
            { "反面离子风电压(V)", "C3050-037" },
            { "叠片台除尘风速(m/s)", "C3050-039" },
            { "离子风电压(V)", "C3050-040" }
        };

        private string[] AnoMachProcDataDictKeys, AnoMachProcDataDictVals;
        private string[] CatMachProcDataDictKeys, CatMachProcDataDictVals;

        private string[] OtherMachProcDataCode = new string[] { "C3050-003", "C3050-004", "C3050-005", "C3050-006", "C3050-007", "C3050-008", "C3050-009", "C3050-010" };

        private string[] ProductConsumeName = new string[] { "正极极卷卷号", "负极极卷卷号", "隔膜卷号", "蓝胶1卷号", "蓝胶2卷号" };
        #endregion

        private List<MachProcSerialnoDataKit> MachProcDataList = new List<MachProcSerialnoDataKit>();
        private object MachProcCollLock = new object();

        private List<OutboundSerialnoDataKit> OutboundDataList = new List<OutboundSerialnoDataKit>();
        private object OutboundDataLock = new object();
        public void ReplaceColumnValue()
        {
            try
            {
                string columnName = "裸电芯条码";
                string columnName1 = "叠片工位";
                string columnName2 = "叠片层数";
                string columnName3 = "极片极性";
                string columnName4 = "单层对齐度结果";
                string columnName5 = "电芯对齐度结果";
                string columnName6 = "极耳正面带料高度";
                string columnName7 = "极耳反面带料高度";
                string columnName8 = "负极层数";
                string columnName9 = "正极层数";

                string Station = "";
                string StationIndex = "";
                string batteryCode = CodeReplaceData.batteryCode;

                string tempPath = $"{PublicVar.Instance.GetRootPath()}{PublicVar.Instance.TempDataDir}\\{CodeReplaceData.batteryNum}.csv";
                string filePath = $"{PublicVar.Instance.GetRootPath()}{PublicVar.Instance.DataDir}\\" +
                                  $"{CodeReplaceData.dateTime:yyyy-MM-dd}\\电芯数据\\{PublicVar.Instance.MachineNo}_" +
                                  $"{CodeReplaceData.dateTime:MMdd_HH-mm-ss}_{CodeReplaceData.batteryCode}.csv";

                if (!File.Exists(tempPath))
                {
                    if (CodeReplaceUnit != null)
                        ComEndPort_Mes.AddExecuteUnit((CodeReplaceUnit, "2", null));

                    ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                              AlarmInfoDataKit.MSG_LEVEL_ALARM,
                                              $"未找到电芯编码 {CodeReplaceData.batteryNum}",
                                              "电芯二维码替换");
                    return;
                }

                bool BatteryAlignResult = true;
                int ngLineCount = 0;
                List<string> validLines = new List<string>();
                List<string> ngLines = new List<string>();
                Dictionary<string, string> ngLineNum = new Dictionary<string, string>();

                string[] lines = File.ReadAllLines(tempPath, System.Text.Encoding.GetEncoding("gb2312"));

                #region 条码替换及电芯NG层数记录
                List<string> headers = lines[0].TrimEnd(',').Split(',').ToList();
                int columnIndex = headers.IndexOf(columnName);
                int columnIndex1 = headers.IndexOf(columnName1);
                int columnIndex2 = headers.IndexOf(columnName2);
                int columnIndex3 = headers.IndexOf(columnName3);
                int columnIndex4 = headers.IndexOf(columnName4);
                int columnIndex5 = headers.IndexOf(columnName5);
                int columnIndex8 = headers.IndexOf(columnName8);
                int columnIndex9 = headers.IndexOf(columnName9);

                if (columnIndex == -1 || columnIndex1 == -1 || columnIndex2 == -1 || columnIndex3 == -1) return;

                if (columnIndex5 != -1) headers.RemoveAt(columnIndex5);
                if (columnIndex4 != -1) headers.RemoveAt(columnIndex4);
                if (columnIndex9 != -1) headers.RemoveAt(columnIndex9);
                if (columnIndex8 != -1) headers.RemoveAt(columnIndex8);

                if (columnIndex4 != -1) headers.Add(columnName4);
                if (columnIndex5 != -1) headers.Add(columnName5);

                validLines.Add(string.Join(",", headers));
                ngLines.Add(string.Join(",", headers));

                List<string> fields_last = new List<string>();
                List<string> fields = new List<string>();

                bool LastTierDataError = false;

                for (int i = 1; i < lines.Length; i++)
                {
                    fields = lines[i].Split(',').ToList();

                    int curTier = -1;
                    if (int.TryParse(fields[columnIndex2], out curTier))
                    {
                        if ((curTier % 2 == 0 && fields[columnIndex3] == "负极") ||
                            (curTier % 2 == 1 && fields[columnIndex3] == "正极"))
                        {
                            ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                                      AlarmInfoDataKit.MSG_LEVEL_ALARM,
                                                      $"电芯数据异常：极性异常！(电芯编码：{CodeReplaceData.batteryNum})",
                                                      "电芯二维码替换");
                        }
                    }
                    else
                        continue;

                    if (i == 1)
                        fields_last = fields;
                    else
                    {
                        int lastTier = -1;
                        if (int.TryParse(fields_last[columnIndex2], out lastTier))
                        {
                            if (lastTier != curTier && !LastTierDataError)
                                validLines.Add(string.Join(",", fields_last));
                            else
                                LastTierDataError = false;

                            if (curTier >= lastTier)
                            {
                                if (i == lines.Length - 1)
                                    validLines.Add(string.Join(",", fields));
                                else
                                    fields_last = fields;
                            }
                            else
                            {
                                LastTierDataError = true;

                                ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                                          AlarmInfoDataKit.MSG_LEVEL_ALARM,
                                                          $"电芯数据异常：层数异常！(电芯编码：{CodeReplaceData.batteryNum})",
                                                          "电芯二维码替换");
                            }
                        }
                    }
                }

                lines = validLines.ToArray();

                validLines = new List<string>();
                validLines.Add(string.Join(",", headers));

                string DateStr = CodeReplaceData.dateTime.ToString("yyyy-MM-dd");
                if (PublicVar.Instance.Enable_AppendPrefixForDateFolder)
                    DateStr = $"{PublicVar.Instance.MachineNo}_{PublicVar.Instance.AppName}_{PublicVar.Instance.DataDir}_{DateStr}";

                for (int i = 1; i < lines.Length; i++)
                {
                    fields = lines[i].TrimEnd(',').Split(',').ToList();

                    if (i == 1 && fields.Count > columnIndex1)
                    {
                        Station = fields[columnIndex1];
                        filePath = $"{PublicVar.Instance.GetRootPath()}{PublicVar.Instance.DataDir}\\{DateStr}\\电芯数据\\" +
                                   $"{PublicVar.Instance.MachineNo}_{Station}_{CodeReplaceData.dateTime:yyyyMMdd_HH-mm-ss}_{batteryCode}.csv";
                    }

                    //将电芯编码替换成电芯二维码
                    if (fields.Count > columnIndex)
                        fields[columnIndex] = batteryCode;

                    bool curTierAlignResult = true;
                    bool batteryAlignResult = true;

                    if (columnIndex5 != -1 && fields.Count > columnIndex5)
                    {
                        batteryAlignResult = fields[columnIndex5] != "NG";
                        fields.RemoveAt(columnIndex5);
                    }

                    if (columnIndex4 != -1 && fields.Count > columnIndex4)
                    {
                        curTierAlignResult = fields[columnIndex4] != "NG";
                        fields.RemoveAt(columnIndex4);
                    }

                    if (columnIndex9 != -1 && fields.Count > columnIndex9)
                    {
                        fields.RemoveAt(columnIndex9);
                    }

                    if (columnIndex8 != -1 && fields.Count > columnIndex8)
                    {
                        fields.RemoveAt(columnIndex8);
                    }

                    if (columnIndex4 != -1) fields.Add(curTierAlignResult ? "OK" : "NG");
                    if (columnIndex5 != -1) fields.Add(batteryAlignResult ? "OK" : "NG");

                    //将单层对齐度NG的数据保存
                    if (!curTierAlignResult)
                    {
                        ngLineCount++;
                        BatteryAlignResult = false;

                        if (fields.Count > columnIndex2 && fields.Count > columnIndex3)
                        {
                            if (ngLineNum.ContainsKey(fields[columnIndex3]))
                                ngLineNum[fields[columnIndex3]] += $"，{fields[columnIndex2]}";
                            else
                                ngLineNum.Add(fields[columnIndex3], $"{fields[columnIndex2]}");
                        }

                        ngLines.Add(string.Join(",", fields));
                    }

                    //判断最后一层电芯对齐度结果是否与单层对齐度综合结果一致
                    if (i == lines.Length - 1 && columnIndex5 != -1)
                    {
                        if (batteryAlignResult != BatteryAlignResult)
                        {
                            ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                                      AlarmInfoDataKit.MSG_LEVEL_ALARM,
                                                      $"电芯对齐度结果与单层对齐度综合结果不一致！(电芯编码：{CodeReplaceData.batteryNum} -> 电芯条码：{batteryCode})",
                                                      "电芯二维码替换");
                        }
                    }

                    validLines.Add(string.Join(",", fields));
                }

                lines = validLines.ToArray();

                if (columnIndex5 != -1)
                {
                    validLines = new List<string>();
                    validLines.Add(string.Join(",", headers));

                    for (int i = 1; i < lines.Length; i++)
                    {
                        fields = lines[i].TrimEnd(',').Split(',').ToList();
                        fields[fields.Count - 1] = BatteryAlignResult ? "OK" : "NG";

                        validLines.Add(string.Join(",", fields));
                    }

                    lines = validLines.ToArray();
                }
                #endregion

                #region 条码出站及设备过程数据
                switch (Station)
                {
                    case "C":
                        StationIndex = "1";
                        break;
                    case "D":
                        StationIndex = "2";
                        break;
                    case "E":
                        StationIndex = "3";
                        break;
                    default:
                        break;
                }

                int[] AnoOutboundDataIdx = null, CatOutboundDataIdx = null;
                int[] AnoMachProcDataIdx = null, CatMachProcDataIdx = null;
                int[] ProductConsumeIdx = null;

                List<OutboundProductParDataKit> OutboundParDataList = new List<OutboundProductParDataKit>();
                List<MachProcParCollMapDataKit> MachProcParDataList = new List<MachProcParCollMapDataKit>();
                List<string> ProductConsumeCode = new List<string>();

                OutboundProductParDataKit otherOutboundParData1 = new OutboundProductParDataKit();
                otherOutboundParData1.parameterCode = "C3050-001";

                OutboundProductParDataKit otherOutboundParData2 = new OutboundProductParDataKit();
                otherOutboundParData2.parameterCode = "C3050-002";

                int columnIndex6 = headers.IndexOf(columnName6);
                int columnIndex7 = headers.IndexOf(columnName7);

                OutboundProductParDataKit OutboundParData;
                MachProcParCollMapDataKit machProcParCollMapData;

                for (int i = 1; i < lines.Length; i++)
                {
                    fields = lines[i].Split(',').ToList();
                    if (fields[columnIndex3] == "正极")
                    {
                        if (AnoOutboundDataIdx == null)
                        {
                            AnoOutboundDataIdx = new int[AnoOutboundDataDictKeys.Length];
                            for (int k = 0; k < AnoOutboundDataIdx.Length; k++)
                                AnoOutboundDataIdx[k] = headers.IndexOf(AnoOutboundDataDictKeys[k]);
                        }

                        for (int k = 0; k < AnoOutboundDataIdx.Length; k++)
                        {
                            if (AnoOutboundDataIdx[k] != -1 && fields.Count > AnoOutboundDataIdx[k])
                            {
                                OutboundParData = new OutboundProductParDataKit();
                                OutboundParData.parameterCode = AnoOutboundDataDictVals[k];
                                OutboundParData.TextValue = fields[AnoOutboundDataIdx[k]];
                                OutboundParData.parameterResults = CompareMesParam(OutboundParData.parameterCode, OutboundParData.TextValue);
                                OutboundParData.seq = i.ToString();

                                OutboundParDataList.Add(OutboundParData);
                            }
                        }

                        //极性是否正确
                        OutboundParData = new OutboundProductParDataKit();
                        OutboundParData.parameterCode = "C3050-011";
                        OutboundParData.TextValue = "OK";
                        OutboundParData.parameterResults = "0";
                        OutboundParData.seq = i.ToString();

                        OutboundParDataList.Add(OutboundParData);

                        //极耳带料高度
                        OutboundParData = new OutboundProductParDataKit();
                        OutboundParData.parameterCode = "C3050-015";

                        if (columnIndex6 != -1 && fields.Count > columnIndex6 && fields[columnIndex6] != "0")
                            OutboundParData.TextValue = fields[columnIndex6];
                        else if (columnIndex7 != -1 && fields.Count > columnIndex7 && fields[columnIndex7] != "0")
                            OutboundParData.TextValue = fields[columnIndex7];
                        else
                            OutboundParData.TextValue = ObtainProcessParData.AnoTabCoatHeight_Std.ToString();

                        OutboundParData.parameterResults = CompareMesParam(OutboundParData.parameterCode, OutboundParData.TextValue);
                        OutboundParData.seq = i.ToString();

                        OutboundParDataList.Add(OutboundParData);

                        //正极叠片层数
                        if (fields.Count > columnIndex2 && int.TryParse(fields[columnIndex2], out int anoTier))
                            otherOutboundParData1.TextValue = (anoTier / 2).ToString();
                        else
                            otherOutboundParData1.TextValue = ObtainProcessParData.AnoTier_Std.ToString();

                        if (i >= lines.Length - 2)
                        {
                            if (AnoMachProcDataIdx == null)
                            {
                                AnoMachProcDataIdx = new int[AnoMachProcDataDictKeys.Length];
                                for (int k = 0; k < AnoMachProcDataIdx.Length; k++)
                                    AnoMachProcDataIdx[k] = headers.IndexOf(AnoMachProcDataDictKeys[k]);
                            }

                            for (int k = 0; k < AnoMachProcDataIdx.Length; k++)
                            {
                                if (AnoMachProcDataIdx[k] != -1 && fields.Count > AnoMachProcDataIdx[k])
                                {
                                    machProcParCollMapData = new MachProcParCollMapDataKit();
                                    machProcParCollMapData.paramno = AnoMachProcDataDictVals[k];
                                    machProcParCollMapData.paramValue = fields[AnoMachProcDataIdx[k]];
                                    machProcParCollMapData.parameterResults = "0";
                                    machProcParCollMapData.collectionTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                                    machProcParCollMapData.location = StationIndex;

                                    MachProcParDataList.Add(machProcParCollMapData);
                                }
                            }
                        }
                    }
                    else
                    {
                        if (CatOutboundDataIdx == null)
                        {
                            CatOutboundDataIdx = new int[CatOutboundDataDictKeys.Length];
                            for (int k = 0; k < CatOutboundDataIdx.Length; k++)
                                CatOutboundDataIdx[k] = headers.IndexOf(CatOutboundDataDictKeys[k]);
                        }

                        for (int k = 0; k < CatOutboundDataIdx.Length; k++)
                        {
                            if (CatOutboundDataIdx[k] != -1 && fields.Count > CatOutboundDataIdx[k])
                            {
                                OutboundParData = new OutboundProductParDataKit();
                                OutboundParData.parameterCode = CatOutboundDataDictVals[k];
                                OutboundParData.TextValue = fields[CatOutboundDataIdx[k]];
                                OutboundParData.parameterResults = CompareMesParam(OutboundParData.parameterCode, OutboundParData.TextValue);
                                OutboundParData.seq = i.ToString();

                                OutboundParDataList.Add(OutboundParData);
                            }
                        }

                        //极性是否正确
                        OutboundParData = new OutboundProductParDataKit();
                        OutboundParData.parameterCode = "C3050-011";
                        OutboundParData.TextValue = "OK";
                        OutboundParData.parameterResults = "0";
                        OutboundParData.seq = i.ToString();

                        OutboundParDataList.Add(OutboundParData);

                        //极耳带料高度
                        OutboundParData = new OutboundProductParDataKit();
                        OutboundParData.parameterCode = "C3050-028";

                        if (columnIndex6 != -1 && fields.Count > columnIndex6 && fields[columnIndex6] != "0")
                            OutboundParData.TextValue = fields[columnIndex6];
                        else if (columnIndex7 != -1 && fields.Count > columnIndex7 && fields[columnIndex7] != "0")
                            OutboundParData.TextValue = fields[columnIndex7];
                        else
                            OutboundParData.TextValue = ObtainProcessParData.CatTabCoatHeight_Std.ToString();

                        OutboundParData.parameterResults = CompareMesParam(OutboundParData.parameterCode, OutboundParData.TextValue);
                        OutboundParData.seq = i.ToString();

                        OutboundParDataList.Add(OutboundParData);

                        //负极叠片层数
                        if (fields.Count > columnIndex2 && int.TryParse(fields[columnIndex2], out int catTier))
                            otherOutboundParData2.TextValue = ((catTier / 2) + 1).ToString();
                        else
                            otherOutboundParData2.TextValue = ObtainProcessParData.CatTier_Std.ToString();

                        if (i >= lines.Length - 2)
                        {
                            if (CatMachProcDataIdx == null)
                            {
                                CatMachProcDataIdx = new int[CatMachProcDataDictKeys.Length];
                                for (int k = 0; k < CatMachProcDataIdx.Length; k++)
                                    CatMachProcDataIdx[k] = headers.IndexOf(CatMachProcDataDictKeys[k]);
                            }

                            for (int k = 0; k < CatMachProcDataIdx.Length; k++)
                            {
                                if (CatMachProcDataIdx[k] != -1 && fields.Count > CatMachProcDataIdx[k])
                                {
                                    machProcParCollMapData = new MachProcParCollMapDataKit();
                                    machProcParCollMapData.paramno = CatMachProcDataDictVals[k];
                                    machProcParCollMapData.paramValue = fields[CatMachProcDataIdx[k]];
                                    machProcParCollMapData.parameterResults = "0";
                                    machProcParCollMapData.collectionTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                                    machProcParCollMapData.location = StationIndex;

                                    MachProcParDataList.Add(machProcParCollMapData);
                                }
                            }
                        }
                    }

                    if (ProductConsumeIdx == null)
                    {
                        ProductConsumeIdx = new int[ProductConsumeName.Length];
                        for (int k = 0; k < ProductConsumeIdx.Length; k++)
                            ProductConsumeIdx[k] = headers.IndexOf(ProductConsumeName[k]);
                    }

                    for (int k = 0; k < ProductConsumeIdx.Length; k++)
                    {
                        if (ProductConsumeIdx[k] != -1 && fields.Count > ProductConsumeIdx[k])
                        {
                            string labelNumber = fields[ProductConsumeIdx[k]];
                            if (!string.IsNullOrEmpty(labelNumber) && !ProductConsumeCode.Contains(labelNumber))
                                ProductConsumeCode.Add(labelNumber);
                        }
                    }
                }

                if (MesParam.Instance.OnlineState)
                {
                    MachProcSerialnoDataKit machProcSerialnoData = new MachProcSerialnoDataKit();
                    machProcSerialnoData.serialno = batteryCode;
                    machProcSerialnoData.paramnoList = new List<MachProcParCollMapDataKit>();
                    machProcSerialnoData.paramnoList.AddRange(MachProcParDataList);

                    lock (MachProcCollLock)
                    {
                        MachProcDataList.Add(machProcSerialnoData);
                    }
                }

                otherOutboundParData1.parameterResults = CompareMesParam(otherOutboundParData1.parameterCode, otherOutboundParData1.TextValue);
                OutboundParDataList.Add(otherOutboundParData1);

                otherOutboundParData2.parameterResults = CompareMesParam(otherOutboundParData2.parameterCode, otherOutboundParData2.TextValue);
                OutboundParDataList.Add(otherOutboundParData2);

                //工位
                OutboundParData = new OutboundProductParDataKit();
                OutboundParData.parameterCode = "C3050-057";
                OutboundParData.TextValue = StationIndex;
                OutboundParData.parameterResults = "0";
                OutboundParDataList.Add(OutboundParData);

                //20260306MES新增参数 发固定值
                OutboundParData = new OutboundProductParDataKit();
                OutboundParData.parameterCode = "C3050-P-003";
                OutboundParData.TextValue = "1";
                OutboundParData.parameterResults = "0";
                OutboundParDataList.Add(OutboundParData);

                OutboundParData = new OutboundProductParDataKit();
                OutboundParData.parameterCode = "C3050-P-004";
                OutboundParData.TextValue = "1";
                OutboundParData.parameterResults = "0";
                OutboundParDataList.Add(OutboundParData);

                OutboundParData = new OutboundProductParDataKit();
                OutboundParData.parameterCode = "C3050-P-005";
                OutboundParData.TextValue = "1";
                OutboundParData.parameterResults = "0";
                OutboundParDataList.Add(OutboundParData);

                for (int i = 0; i < OtherMachProcDataCode.Length; i++)
                {
                    OutboundParData = new OutboundProductParDataKit();
                    OutboundParData.parameterCode = OtherMachProcDataCode[i];
                    OutboundParData.TextValue = "NoValue";
                    OutboundParData.parameterResults = "0";
                    OutboundParDataList.Add(OutboundParData);
                }

                OutboundSerialnoDataKit outboundSerialnoData = new OutboundSerialnoDataKit();
                outboundSerialnoData.serialno = batteryCode;
                outboundSerialnoData.ProductionMode = MesParam.Instance.ProductionMode.ToString();

                outboundSerialnoData.inboundDate = GetDateTimeFormat(CodeReplaceData.codeScanTime);
                outboundSerialnoData.outBoundDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                int batteryNGType = 0;

                //电芯NG类型
                if ((!string.IsNullOrEmpty(CodeReplaceData.batteryNGType) && CodeReplaceData.batteryNGType != "0") || !BatteryAlignResult)
                {
                    batteryNGType = int.Parse(CodeReplaceData.batteryNGType);
                }
                else if (ObtainProcessParData == null)
                {
                    batteryNGType = -1;
                }
                else if (lines.Length - 1 != ObtainProcessParData.AnoTier_Std + ObtainProcessParData.CatTier_Std)
                {
                    batteryNGType = -2;
                }

                if (batteryNGType != 0)
                {
                    if (MesParam.Instance.BatteryNGTypeList.Any(x => x.id == batteryNGType))
                    {
                        outboundSerialnoData.reasonList = new List<OutboundReasonDataKit>();

                        OutboundReasonDataKit outboundReasonData = new OutboundReasonDataKit();
                        outboundReasonData.reasonCode = MesParam.Instance.BatteryNGTypeList.Where(x => x.id == batteryNGType).ToArray()[0].NGCode;

                        outboundSerialnoData.reasonList.Add(outboundReasonData);
                    }
                    else
                    {
                        ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                                  AlarmInfoDataKit.MSG_LEVEL_ALARM,
                                                  $"未定义ID为 {batteryNGType} 的电芯NG类型",
                                                  "电芯二维码替换");
                    }
                }

                //物料消耗信息
                outboundSerialnoData.ProductConsume = new List<OutboundProductConsumeDataKit>();

                if (CodeReplaceData.materialCode != null && CodeReplaceData.materialCode.Length > 0 &&
                    CodeReplaceData.materialUseQty != null && CodeReplaceData.materialUseQty.Length > 0 &&
                    CodeReplaceData.materialUseUp != null && CodeReplaceData.materialUseUp.Length > 0)
                {
                    for (int i = 0; i < CodeReplaceData.materialCode.Length; i++)
                    {
                        if (!string.IsNullOrEmpty(CodeReplaceData.materialCode[i]) && !string.IsNullOrEmpty(CodeReplaceData.materialUseQty[i]))
                        {
                            OutboundProductConsumeDataKit outboundProductConsumeData = new OutboundProductConsumeDataKit();
                            outboundProductConsumeData.labelNumber = CodeReplaceData.materialCode[i];
                            outboundProductConsumeData.qty = CodeReplaceData.materialUseQty[i];
                            outboundProductConsumeData.isConsumed = CodeReplaceData.materialUseUp[i];

                            outboundSerialnoData.ProductConsume.Add(outboundProductConsumeData);
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < ProductConsumeCode.Count; i++)
                    {
                        OutboundProductConsumeDataKit outboundProductConsumeData = new OutboundProductConsumeDataKit();
                        outboundProductConsumeData.labelNumber = ProductConsumeCode[i];
                        outboundProductConsumeData.qty = "30";
                        outboundProductConsumeData.isConsumed = "0";

                        outboundSerialnoData.ProductConsume.Add(outboundProductConsumeData);
                    }
                }

                outboundSerialnoData.productParam = new List<OutboundProductParDataKit>();
                outboundSerialnoData.productParam.AddRange(OutboundParDataList);

                lock (OutboundDataLock)
                {
                    OutboundDataList.Add(outboundSerialnoData);
                }
                #endregion

                FileInfo fileInfo = new FileInfo(filePath);
                if (!fileInfo.Directory.Exists)
                    fileInfo.Directory.Create();

                File.WriteAllLines(filePath, lines, System.Text.Encoding.GetEncoding("gb2312"));

                if (PublicVar.Instance.IsDelTempBatteryData)
                    File.Delete(tempPath);

                #region 电芯NG层数统计
                StatisticsResult statisticsResult = new StatisticsResult();
                statisticsResult.BatteryCode = CodeReplaceData.batteryCode;
                statisticsResult.Date = CodeReplaceData.dateTime;
                statisticsResult.ValidFlag = true;
                statisticsResult.Station = Station;

                if (!BatteryAlignResult)
                {
                    statisticsResult.Result = false;
                    statisticsResult.Remark = $"NG总层数：{ngLineCount} 层";
                    if (ngLineNum.Count > 0)
                    {
                        statisticsResult.Remark += " (";
                        foreach (string key in ngLineNum.Keys)
                        {
                            statisticsResult.Remark += $"{key}:{ngLineNum[key]};";
                        }
                        statisticsResult.Remark += ")";
                    }

                    if (Station == "C")
                        statisticsResult.NGReason = NGReason_Battery.BatteryAlignNG_C;
                    else if (Station == "D")
                        statisticsResult.NGReason = NGReason_Battery.BatteryAlignNG_D;
                    else if (Station == "E")
                        statisticsResult.NGReason = NGReason_Battery.BatteryAlignNG_E;

                    Logger.Data.ReceiveTransferData(statisticsResult);

                    string ngFilePath = $"{PublicVar.Instance.GetRootPath()}{PublicVar.Instance.DataDir}\\" +
                                        $"{CodeReplaceData.dateTime:yyyy-MM-dd}\\NG电芯数据\\{PublicVar.Instance.MachineNo}_" +
                                        $"{Station}_{CodeReplaceData.dateTime:MMdd_HH-mm-ss}_{CodeReplaceData.batteryCode}.csv";

                    fileInfo = new FileInfo(ngFilePath);
                    if (!fileInfo.Directory.Exists)
                        fileInfo.Directory.Create();

                    File.WriteAllLines(ngFilePath, ngLines, System.Text.Encoding.GetEncoding("gb2312"));
                }
                else
                    statisticsResult.Result = true;

                ReceiveStatisticsData(statisticsResult);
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

                ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                          AlarmInfoDataKit.MSG_LEVEL_ERROR,
                                          ex.Message + ":" + source,
                                          source);
            }
            finally
            {
                CodeReplacingFlag = false;
            }
        }

        private string CompareMesParam(string paramCode, string paramValueStr)
        {
            try
            {
                if (ObtainProcessParData == null)
                    return "0";

                if (string.IsNullOrEmpty(paramCode) ||
                    string.IsNullOrEmpty(paramValueStr))
                    return "0";

                double paramValue = 0;
                if (!double.TryParse(paramValueStr, out paramValue))
                    return "0";

                double paramStd = 0, paramMax = 0, paramMin = 0;
                switch (paramCode)
                {
                    case "C3050-001":
                        paramStd = ObtainProcessParData.AnoTier_Std;
                        paramMax = ObtainProcessParData.AnoTier_Max;
                        paramMin = ObtainProcessParData.AnoTier_Min;
                        break;
                    case "C3050-002":
                        paramStd = ObtainProcessParData.CatTier_Std;
                        paramMax = ObtainProcessParData.CatTier_Max;
                        paramMin = ObtainProcessParData.CatTier_Min;
                        break;
                    case "C3050-012":
                        paramStd = ObtainProcessParData.AnoCoilTension_Std;
                        paramMax = ObtainProcessParData.AnoCoilTension_Max;
                        paramMin = ObtainProcessParData.AnoCoilTension_Min;
                        break;
                    case "C3050-013":
                        paramStd = ObtainProcessParData.AnoFeedLength_Std;
                        paramMax = ObtainProcessParData.AnoFeedLength_Max;
                        paramMin = ObtainProcessParData.AnoFeedLength_Min;
                        break;
                    case "C3050-015":
                        paramStd = ObtainProcessParData.AnoTabCoatHeight_Std;
                        paramMax = ObtainProcessParData.AnoTabCoatHeight_Max;
                        paramMin = ObtainProcessParData.AnoTabCoatHeight_Min;
                        break;
                    case "C3050-016":
                        paramStd = ObtainProcessParData.AnoElecWidth_Std;
                        paramMax = ObtainProcessParData.AnoElecWidth_Max;
                        paramMin = ObtainProcessParData.AnoElecWidth_Min;
                        break;
                    case "C3050-017":
                        paramStd = ObtainProcessParData.AnoElecHeight_Std;
                        paramMax = ObtainProcessParData.AnoElecHeight_Max;
                        paramMin = ObtainProcessParData.AnoElecHeight_Min;
                        break;
                    case "C3050-018":
                        paramStd = ObtainProcessParData.AnoTabWidth_Std;
                        paramMax = ObtainProcessParData.AnoTabWidth_Max;
                        paramMin = ObtainProcessParData.AnoTabWidth_Min;
                        break;
                    case "C3050-019":
                        paramStd = ObtainProcessParData.AnoTabHeight_Std;
                        paramMax = ObtainProcessParData.AnoTabHeight_Max;
                        paramMin = ObtainProcessParData.AnoTabHeight_Min;
                        break;
                    case "C3050-020":
                        paramStd = ObtainProcessParData.AnoLongShoulder_Std;
                        paramMax = ObtainProcessParData.AnoLongShoulder_Max;
                        paramMin = ObtainProcessParData.AnoLongShoulder_Min;
                        break;
                    case "C3050-025":
                        paramStd = ObtainProcessParData.CatCoilTension_Std;
                        paramMax = ObtainProcessParData.CatCoilTension_Max;
                        paramMin = ObtainProcessParData.CatCoilTension_Min;
                        break;
                    case "C3050-026":
                        paramStd = ObtainProcessParData.CatFeedLength_Std;
                        paramMax = ObtainProcessParData.CatFeedLength_Max;
                        paramMin = ObtainProcessParData.CatFeedLength_Min;
                        break;
                    case "C3050-028":
                        paramStd = ObtainProcessParData.CatTabCoatHeight_Std;
                        paramMax = ObtainProcessParData.CatTabCoatHeight_Max;
                        paramMin = ObtainProcessParData.CatTabCoatHeight_Min;
                        break;
                    case "C3050-029":
                        paramStd = ObtainProcessParData.CatElecWidth_Std;
                        paramMax = ObtainProcessParData.CatElecWidth_Max;
                        paramMin = ObtainProcessParData.CatElecWidth_Min;
                        break;
                    case "C3050-030":
                        paramStd = ObtainProcessParData.CatElecHeight_Std;
                        paramMax = ObtainProcessParData.CatElecHeight_Max;
                        paramMin = ObtainProcessParData.CatElecHeight_Min;
                        break;
                    case "C3050-031":
                        paramStd = ObtainProcessParData.CatTabWidth_Std;
                        paramMax = ObtainProcessParData.CatTabWidth_Max;
                        paramMin = ObtainProcessParData.CatTabWidth_Min;
                        break;
                    case "C3050-032":
                        paramStd = ObtainProcessParData.CatTabHeight_Std;
                        paramMax = ObtainProcessParData.CatTabHeight_Max;
                        paramMin = ObtainProcessParData.CatTabHeight_Min;
                        break;
                    case "C3050-033":
                        paramStd = ObtainProcessParData.CatLongShoulder_Std;
                        paramMax = ObtainProcessParData.CatLongShoulder_Max;
                        paramMin = ObtainProcessParData.CatLongShoulder_Min;
                        break;
                    case "C3050-038":
                        paramStd = ObtainProcessParData.SepaTension_Std;
                        paramMax = ObtainProcessParData.SepaTension_Max;
                        paramMin = ObtainProcessParData.SepaTension_Min;
                        break;
                    case "C3050-041":
                        paramStd = ObtainProcessParData.AnoToCat_LtUp_Up_Std;
                        paramMax = ObtainProcessParData.AnoToCat_LtUp_Up_Max;
                        paramMin = ObtainProcessParData.AnoToCat_LtUp_Up_Min;
                        break;
                    case "C3050-042":
                        paramStd = ObtainProcessParData.AnoToCat_LtUp_Lt_Std;
                        paramMax = ObtainProcessParData.AnoToCat_LtUp_Lt_Max;
                        paramMin = ObtainProcessParData.AnoToCat_LtUp_Lt_Min;
                        break;
                    case "C3050-043":
                        paramStd = ObtainProcessParData.AnoToCat_RtUp_Up_Std;
                        paramMax = ObtainProcessParData.AnoToCat_RtUp_Up_Max;
                        paramMin = ObtainProcessParData.AnoToCat_RtUp_Up_Min;
                        break;
                    case "C3050-044":
                        paramStd = ObtainProcessParData.AnoToCat_RtUp_Rt_Std;
                        paramMax = ObtainProcessParData.AnoToCat_RtUp_Rt_Max;
                        paramMin = ObtainProcessParData.AnoToCat_RtUp_Rt_Min;
                        break;
                    case "C3050-045":
                        paramStd = ObtainProcessParData.AnoToCat_LtDo_Do_Std;
                        paramMax = ObtainProcessParData.AnoToCat_LtDo_Do_Max;
                        paramMin = ObtainProcessParData.AnoToCat_LtDo_Do_Min;
                        break;
                    case "C3050-046":
                        paramStd = ObtainProcessParData.AnoToCat_LtDo_Lt_Std;
                        paramMax = ObtainProcessParData.AnoToCat_LtDo_Lt_Max;
                        paramMin = ObtainProcessParData.AnoToCat_LtDo_Lt_Min;
                        break;
                    case "C3050-047":
                        paramStd = ObtainProcessParData.AnoToCat_RtDo_Do_Std;
                        paramMax = ObtainProcessParData.AnoToCat_RtDo_Do_Max;
                        paramMin = ObtainProcessParData.AnoToCat_RtDo_Do_Min;
                        break;
                    case "C3050-048":
                        paramStd = ObtainProcessParData.AnoToCat_RtDo_Rt_Std;
                        paramMax = ObtainProcessParData.AnoToCat_RtDo_Rt_Max;
                        paramMin = ObtainProcessParData.AnoToCat_RtDo_Rt_Min;
                        break;
                    case "C3050-049":
                        paramStd = ObtainProcessParData.CatToSepa_LtUp_Up_Std;
                        paramMax = ObtainProcessParData.CatToSepa_LtUp_Up_Max;
                        paramMin = ObtainProcessParData.CatToSepa_LtUp_Up_Min;
                        break;
                    case "C3050-050":
                        paramStd = ObtainProcessParData.CatToSepa_LtUp_Lt_Std;
                        paramMax = ObtainProcessParData.CatToSepa_LtUp_Lt_Max;
                        paramMin = ObtainProcessParData.CatToSepa_LtUp_Lt_Min;
                        break;
                    case "C3050-051":
                        paramStd = ObtainProcessParData.CatToSepa_RtUp_Up_Std;
                        paramMax = ObtainProcessParData.CatToSepa_RtUp_Up_Max;
                        paramMin = ObtainProcessParData.CatToSepa_RtUp_Up_Min;
                        break;
                    case "C3050-052":
                        paramStd = ObtainProcessParData.CatToSepa_RtUp_Rt_Std;
                        paramMax = ObtainProcessParData.CatToSepa_RtUp_Rt_Max;
                        paramMin = ObtainProcessParData.CatToSepa_RtUp_Rt_Min;
                        break;
                    case "C3050-053":
                        paramStd = ObtainProcessParData.CatToSepa_LtDo_Do_Std;
                        paramMax = ObtainProcessParData.CatToSepa_LtDo_Do_Max;
                        paramMin = ObtainProcessParData.CatToSepa_LtDo_Do_Min;
                        break;
                    case "C3050-054":
                        paramStd = ObtainProcessParData.CatToSepa_LtDo_Lt_Std;
                        paramMax = ObtainProcessParData.CatToSepa_LtDo_Lt_Max;
                        paramMin = ObtainProcessParData.CatToSepa_LtDo_Lt_Min;
                        break;
                    case "C3050-055":
                        paramStd = ObtainProcessParData.CatToSepa_RtDo_Do_Std;
                        paramMax = ObtainProcessParData.CatToSepa_RtDo_Do_Max;
                        paramMin = ObtainProcessParData.CatToSepa_RtDo_Do_Min;
                        break;
                    case "C3050-056":
                        paramStd = ObtainProcessParData.CatToSepa_RtDo_Rt_Std;
                        paramMax = ObtainProcessParData.CatToSepa_RtDo_Rt_Max;
                        paramMin = ObtainProcessParData.CatToSepa_RtDo_Rt_Min;
                        break;
                    default:
                        return "0";
                }

                if (paramStd == 0 && paramMax == 0 && paramMin == 0)
                    return "0";

                if (paramValue >= paramMin && paramValue <= paramMax)
                    return "0";
                else
                    return "1";
            }
            catch (Exception ex)
            {
                string source;
                int index = ex.StackTrace.IndexOf("\r");
                if (index != -1)
                    source = ex.StackTrace.Substring(0, index);
                else
                    source = ex.StackTrace;

                ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                          AlarmInfoDataKit.MSG_LEVEL_ERROR,
                                          ex.Message + ":" + source,
                                          "电芯数据校验");

                return "1";
            }
        }

        private string GetDateTimeFormat(string dateTimeStr)
        {
            if (string.IsNullOrEmpty(dateTimeStr))
                return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            int index = dateTimeStr.LastIndexOf('-');
            if (index != -1)
                return dateTimeStr.Remove(index, 1).Insert(index, " ");
            else
                return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }
        #endregion

        #region 服务器操作
        private void btn_StartServer_Click(object sender, EventArgs e)
        {
            try
            {
                if (btn_StartServer.Text == "开启服务器")
                {
                    #region 正则表达式
                    if (!System.Text.RegularExpressions.Regex.IsMatch(tb_ServerIP.Text, @"^\d+(\.{1}\d+){3,}$+"))
                    {
                        MessageBox.Show("服务器IP 输入格式不正确！", "提示");
                        return;
                    }

                    if (!System.Text.RegularExpressions.Regex.IsMatch(tb_ServerPort.Text, @"^\d+$+"))
                    {
                        MessageBox.Show("端口号 输入格式不正确！", "提示");
                        return;
                    }
                    #endregion

                    if (StartServer())
                    {
                        btn_StartServer.Text = "关闭服务器";
                        pb_ServerState.Image = Resources.yuan_green;
                        MessageBox.Show("服务器启动成功！");
                    }
                }
                else
                {
                    if (CloseServer())
                    {
                        btn_StartServer.Text = "开启服务器";
                        pb_ServerState.Image = Resources.yuan_red;
                        MessageBox.Show("服务器关闭成功！");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(btn_StartServer.Text + "失败：" + ex.Message);
            }
        }

        public bool StartServer()
        {
            bool ret = false;

            try
            {
                SocketServer = new SocketServer(tb_ServerIP.Text.Trim(), int.Parse(tb_ServerPort.Text.Trim()));
                SocketServer.eventReceiveData += OnReceiveClientData;
                SocketServer.SocketMsgCallBackEvent += OnSocketMsgCallBackEvemt;
                SocketServer.StartServer();

                ret = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("服务器启动失败：" + ex.Message);
            }

            return ret;
        }

        public bool CloseServer()
        {
            bool ret = false;

            try
            {
                if (SocketServer != null)
                    SocketServer.Close();

                ret = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("服务器关闭失败：" + ex.Message);
            }

            return ret;
        }

        private void btn_SavePar_Click(object sender, EventArgs e)
        {
            #region 正则表达式
            if (!System.Text.RegularExpressions.Regex.IsMatch(tb_ServerIP.Text, @"^\d+(\.{1}\d+){3,}$+"))
            {
                MessageBox.Show("服务器IP 输入格式不正确！", "提示");
                return;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(tb_ServerPort.Text, @"^\d+$+"))
            {
                MessageBox.Show("端口号 输入格式不正确！", "提示");
                return;
            }
            #endregion

            ServerNet.NetIP = tb_ServerIP.Text.Trim();
            ServerNet.NetPort = int.Parse(tb_ServerPort.Text.Trim());

            bool ret = ServerNet.SaveXml(NetPath);

            if (ret)
                MessageBox.Show("保存成功！");
            else
                MessageBox.Show("保存失败！");
        }

        private void treeView_SelectFunc_AfterSelect(object sender, TreeViewEventArgs e)
        {
            try
            {
                pg_AddrInfo.SelectedObject = e.Node.Tag;
                //pg_AddrInfo.ExpandAllGridItems();    //展开
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "提示");
            }
        }

        private List<EquipAlarmDataKit> EquipAlarmDataList = new List<EquipAlarmDataKit>();
        private object EquipAlarmLock = new object();

        private List<(ComUnit_AcqSignal, string)> InboundDataList = new List<(ComUnit_AcqSignal, string)>();
        private object InboundDataLock = new object();
        public void OnReceiveClientData(SocketTransferDataKit transferInfoData)
        {
            try
            {
                if (transferInfoData == null || transferInfoData.DeviceID == -1) return;

                if (transferInfoData.DeviceID == -99999)
                {
                    if (!(transferInfoData is EquipAlarmDataKit equipAlarmData))
                        return;

                    if (MesParam.Instance.OnlineState)
                    {
                        lock (EquipAlarmLock)
                        {
                            EquipAlarmDataList.Add(equipAlarmData);
                        }
                    }

                    string dataInfo = "报警编码：";
                    for (int i = 0; i < equipAlarmData.AlarmDetailDataList.Count; i++)
                        dataInfo += equipAlarmData.AlarmDetailDataList[i].Address + ";";

                    TransferLogDataKit infoData = new TransferLogDataKit("报警采集->MES", dataInfo);
                    ALogHelper.ReceiveLogData(infoData);
                    Logger.Data.ReceiveTransferData(infoData);
                }
                else
                {
                    if (!(transferInfoData is OrderInfoDataKit orderInfoData))
                        return;

                    if (orderInfoData.OrderID == -99999)
                        return;

                    ComUnit_AcqSignal[] AcqSignalUnits = SignalUnitArr.Where(x => x.DeviceID == orderInfoData.DeviceID).ToArray();
                    ComUnit_ScanSignal[] ScanSignalUnits = ScanUnitArr.Where(x => x.DeviceID == orderInfoData.DeviceID).ToArray();

                    if (AcqSignalUnits.Length > 0)
                    {
                        string dataInfo = "";
                        if (orderInfoData.Result)
                        {
                            dataInfo = $"设备ID:{orderInfoData.DeviceID}  命令ID:{orderInfoData.OrderID}  触发ID:{orderInfoData.TriggerID}  " +
                                       $"反馈结果:{orderInfoData.Result}  反馈数据:{orderInfoData.Data}";
                        }
                        else
                        {
                            dataInfo = $"设备ID:{orderInfoData.DeviceID}  命令ID:{orderInfoData.OrderID}  触发ID:{orderInfoData.TriggerID}  " +
                                       $"反馈结果:{orderInfoData.Result}  NG原因:{orderInfoData.Reason}  反馈数据:{orderInfoData.Data}";
                        }

                        TransferLogDataKit infoData = new TransferLogDataKit("客户端->MES", dataInfo);
                        ALogHelper.ReceiveLogData(infoData);
                        Logger.Data.ReceiveTransferData(infoData);

                        AcqSignalUnits = AcqSignalUnits.Where(x => x.OrderID == orderInfoData.OrderID).ToArray();

                        if (AcqSignalUnits.Length > 0)
                        {
                            if (orderInfoData.Result && (MesParam.Instance.OnlineState || MesParam.Instance.OfflineDataUploadFlag))
                            {
                                lock (InboundDataLock)
                                {
                                    if (!InboundDataList.Contains((AcqSignalUnits[0], orderInfoData.Data)))
                                        InboundDataList.Add((AcqSignalUnits[0], orderInfoData.Data));
                                }
                            }
                            else
                                ComEndPort_Signal.AddExecuteUnit((AcqSignalUnits[0], orderInfoData.Result ? "1" : "2", new string[] { orderInfoData.Data }));
                        }
                    }
                    else if (ScanSignalUnits.Length > 0)
                    {
                        string dataInfo = $"设备ID:{orderInfoData.DeviceID}  反馈结果:{orderInfoData.Result}  条码数据:{orderInfoData.Data}";
                        TransferLogDataKit infoData = new TransferLogDataKit("客户端->MES", dataInfo);
                        ALogHelper.ReceiveLogData(infoData);
                        Logger.Data.ReceiveTransferData(infoData);

                        ScanCodeDataKit scanCodeData = new ScanCodeDataKit();
                        scanCodeData.Time = DateTime.Now;
                        scanCodeData.DeviceID = orderInfoData.DeviceID;
                        scanCodeData.Result = orderInfoData.Result;
                        scanCodeData.CodeData = orderInfoData.Data;

                        lock (ScanSignalLock)
                        {
                            ScanCodeDataList.Add(scanCodeData);
                        }
                    }
                    else
                    {
                        string dataInfo = $"MES配置不存在设备ID:{orderInfoData.DeviceID}";
                        TransferLogDataKit infoData = new TransferLogDataKit("客户端->MES", dataInfo);
                        ALogHelper.ReceiveLogData(infoData);
                        Logger.Data.ReceiveTransferData(infoData);
                    }
                }
            }
            catch (Exception ex)
            {
                string message = ex.Message;
                ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                          AlarmInfoDataKit.MSG_LEVEL_ALARM,
                                          "服务器接收数据异常：" + message, Text);
            }
        }

        private void btn_Send_Click(object sender, EventArgs e)
        {
            OrderInfoDataKit orderInfoData = new OrderInfoDataKit();
            orderInfoData.DeviceID = int.Parse(tb_DevID.Text.Trim());
            orderInfoData.OrderID = int.Parse(tb_OrderID.Text.Trim());

            SendOrderInfo(orderInfoData);
        }

        private void SendOrderInfo(OrderInfoDataKit orderInfoData)
        {
            try
            {
                if (SocketServer != null)
                {
                    TriggerID++;

                    orderInfoData.TriggerID = TriggerID;
                    SocketServer.Send(orderInfoData);

                    string data = string.IsNullOrEmpty(orderInfoData.Data) ? "null" : orderInfoData.Data;
                    string dataInfo = $"设备ID:{orderInfoData.DeviceID}  命令ID:{orderInfoData.OrderID}  触发ID:{orderInfoData.TriggerID}  数据:{data}";
                    TransferLogDataKit infoData = new TransferLogDataKit("MES->客户端", dataInfo);
                    ALogHelper.ReceiveLogData(infoData);
                    Logger.Data.ReceiveTransferData(infoData);
                }
            }
            catch (Exception ex)
            {
                string message = ex.Message;
                ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                          AlarmInfoDataKit.MSG_LEVEL_ALARM,
                                          "服务器发送数据异常：" + message, Text);
            }
        }

        private void OnSocketMsgCallBackEvemt(SocketMsgCallBackEventArgs e)
        {
            ALogHelper.ReceiveLogData(e.type, e.level, e.describe, e.source);
        }
        #endregion

        #region 功能按钮
        private void notifyIcon1_DoubleClick(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Minimized)
                this.WindowState = FormWindowState.Normal;

            if (!this.Visible)
                this.Visible = true;

            this.Show();
            this.Activate();
        }

        private void 主界面ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Minimized)
                this.WindowState = FormWindowState.Normal;

            if (!this.Visible)
                this.Visible = true;

            this.Show();
        }

        private void 系统配置ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var collect = Application.OpenForms[nameof(ComSettingForm)];
            if (collect != null)
            {
                if (collect.WindowState == FormWindowState.Minimized)
                    collect.WindowState = FormWindowState.Normal;

                if (!collect.Visible)
                    collect.Visible = true;

                return;
            }

            ComSettingForm dlg = new ComSettingForm();
            dlg.SetComEndPort(ComEndPortList);
            dlg.ComEndPortChangeAction += () =>
            {
                UpdateComUnit();
            };
            dlg.MesParamChangeAction += () =>
            {
                UpdateMesState();
            };
            dlg.StartPosition = FormStartPosition.CenterScreen;
            dlg.Show();
        }

        private void 退出系统ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            IsAlive = false;
            this.Close();
        }

        private void 用户登录ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var collect = Application.OpenForms[nameof(FormLogin)];
            if (collect != null)
            {
                if (collect.WindowState == FormWindowState.Minimized)
                    collect.WindowState = FormWindowState.Normal;

                if (!collect.Visible)
                    collect.Visible = true;

                return;
            }

            FormLogin dlg = new FormLogin();
            dlg.StartPosition = FormStartPosition.CenterScreen;
            dlg.FormClosed += (sender1, e1) =>
            {
                UpdateLoginStatus();
            };
            dlg.Show();
        }

        private void 注销登录ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoginHelper.Instance.User = EUserLevel.E_None;
            //UpdateLoginStatus();
        }

        private void UpdateLoginStatus()
        {
            string text = LimitManager.UserName;
            Invoke((EventHandler)delegate
            {
                ts_User.Text = text;

                switch (LimitManager.User)
                {
                    case (byte)EUserLevel.E_Developer:
                        系统配置ToolStripMenuItem.Enabled = true;
                        pl_Server.Enabled = true;
                        pl_Order.Enabled = true;
                        pb_MesState.Enabled = true;
                        pl_ProMode.Enabled = true;
                        pl_EquipInfo.Enabled = true;
                        dataGridView2.Height = 411;
                        btn_ManualParam.Enabled = true;
                        break;
                    case (byte)EUserLevel.E_Administrator:
                        系统配置ToolStripMenuItem.Enabled = false;
                        pl_Server.Enabled = true;
                        pl_Order.Enabled = true;
                        pb_MesState.Enabled = true;
                        pl_ProMode.Enabled = true;
                        pl_EquipInfo.Enabled = true;
                        dataGridView2.Height = 684;
                        btn_ManualParam.Enabled = true;
                        break;
                    case (byte)EUserLevel.E_Engineer:
                        系统配置ToolStripMenuItem.Enabled = false;
                        pl_Server.Enabled = true;
                        pl_Order.Enabled = true;
                        pb_MesState.Enabled = false;
                        pl_ProMode.Enabled = false;
                        pl_EquipInfo.Enabled = false;
                        dataGridView2.Height = 684;
                        btn_ManualParam.Enabled = false;
                        break;
                    case (byte)EUserLevel.E_Operator:
                    case (byte)EUserLevel.E_None:
                        系统配置ToolStripMenuItem.Enabled = false;
                        pl_Server.Enabled = false;
                        pl_Order.Enabled = false;
                        pb_MesState.Enabled = false;
                        pl_ProMode.Enabled = false;
                        pl_EquipInfo.Enabled = false;
                        dataGridView2.Height = 684;
                        btn_ManualParam.Enabled = false;
                        break;
                    default:
                        break;
                }
            });
        }

        private void ts_ComState_ButtonClick(object sender, EventArgs e)
        {
            for (int i = 0; i < ComEndPortList.Count; i++)
            {
                if (ComEndPortList[i].Connected)
                    contextMenuStripComState.Items[i].Image = Resources.zhengque;
                else
                    contextMenuStripComState.Items[i].Image = Resources.cuowu;
            }

            ts_ComState.DropDownDirection = ToolStripDropDownDirection.AboveLeft;
            ts_ComState.ShowDropDown();
        }

        public override void pb_Close_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private delegate void UpdateDataGridViewHandler(DataGridView dataGridView, string[] data);

        private void UpdateDataGridView(DataGridView dataGridView, string[] data)
        {
            try
            {
                if (dataGridView.InvokeRequired)
                {
                    UpdateDataGridViewHandler d = new UpdateDataGridViewHandler(UpdateDataGridView);
                    this.Invoke(d, dataGridView, data);
                }
                else
                {
                    if (dataGridView.RowCount >= 300)
                        dataGridView.Rows.RemoveAt(0);

                    dataGridView.Rows.Add(data);

                    int count = dataGridView.Rows.Count;
                    dataGridView.CurrentCell = dataGridView.Rows[count - 1].Cells[0];
                }
            }
            catch (Exception ex)
            {
                ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                          AlarmInfoDataKit.MSG_LEVEL_ALARM,
                                          ex.Message, this.Text);
            }
        }

        private void treeView_InsideIP_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (treeView_InsideIP.SelectedNode == null)
                return;

            string CurNetIP = treeView_InsideIP.SelectedNode.Tag.ToString();
            string CurAddr = $"\\\\{CurNetIP}\\{MesParam.Instance.ShareFolderName}";

            Ping ping = new Ping();
            PingReply reply = ping.Send(CurNetIP);

            tb_LinkState.Text = "";
            if (reply.Status == IPStatus.Success)
            {
                tb_LinkState.Text = "主机可达";

                if (TreeViewHelper.IsFolderShared(CurAddr))
                    tb_LinkState.Text += "-找到共享盘";
                else
                    tb_LinkState.Text += "-未找到共享盘";
            }
            else
                tb_LinkState.Text = "主机不可达";
        }
        #endregion

        #region 图片上传MES
        private void UploadPictrueFunc()
        {
            while (IsAlive)
            {
                try
                {
                    string[] NetIPArray = MesParam.Instance.IntranetInfoDataList.Select(x => x.NetIP).ToArray();

                    for (int i = 0; i < NetIPArray.Length; i++)
                    {
                        string CurNetIP = NetIPArray[i];
                        string CurShareFolder = $"\\\\{NetIPArray[i]}\\{MesParam.Instance.ShareFolderName}";
                        string CurFolderPath = $"\\\\{NetIPArray[i]}\\{MesParam.Instance.ShareFolderName}\\{MesParam.Instance.NGFolderName}";

                        Ping ping = new Ping();
                        PingReply reply = ping.Send(CurNetIP);

                        if (reply.Status != IPStatus.Success ||
                            !TreeViewHelper.IsFolderShared(CurShareFolder) ||
                            !Directory.Exists(CurFolderPath))
                            continue;

                        UploadPictrue(CurFolderPath, CurFolderPath, 10);
                    }
                }
                catch (Exception ex)
                {
                    string source;
                    int index = ex.StackTrace.IndexOf("\r");
                    if (index != -1)
                        source = ex.StackTrace.Substring(0, index);
                    else
                        source = ex.StackTrace;

                    ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                              AlarmInfoDataKit.MSG_LEVEL_ERROR,
                                              ex.Message + ":" + source,
                                              source);
                }

                Thread.Sleep(1000);
            }
        }

        public bool UploadPictrue(string strFromPath, string rootPath, int SleepTime)
        {
            bool ret = true;
            try
            {
                string[] strFiles = Directory.GetFiles(strFromPath);

                for (int i = 0; i < strFiles.Length; i++)
                {
                    System.IO.FileInfo File = new FileInfo(strFiles[i]);
                    if (File.Extension == ".png" || File.Extension == ".jpg" || File.Extension == ".jpeg" ||
                        File.Extension == ".bmp" || File.Extension == ".tif")
                    {
                        if (FileHelper.IsOccupied(File.FullName))
                            continue;

                        string filePath = File.FullName.Substring(rootPath.Length, File.FullName.Length - rootPath.Length);

                        NGPictureDataKit ngPictureData = new NGPictureDataKit();
                        ngPictureData.picPath = File.FullName;
                        ngPictureData.uploadPath = MesParam.Instance.UploadNGPictruePath + filePath;

                        MesResponseDataKit mesResult = MesClient.UploadNGPicture(ngPictureData);
                        if (mesResult != null && mesResult.resultCode == "0")
                            File.Delete();

                        Thread.Sleep(SleepTime);
                    }
                }

                DirectoryInfo DirInfo = new DirectoryInfo(strFromPath);
                DirectoryInfo[] ChildPath = DirInfo.GetDirectories();
                for (int i = 0; i < ChildPath.Length; i++)
                {
                    string strZiPath = strFromPath + "\\" + ChildPath[i].ToString();
                    UploadPictrue(strZiPath, rootPath, SleepTime);
                }

                if (DirInfo.GetDirectories().Length == 0 &&
                    DirInfo.GetFiles().Length == 0 &&
                    DirInfo.CreationTime.Date != DateTime.Now.Date)
                    DirInfo.Delete();
            }
            catch
            {
                ret = false;
            }

            return ret;
        }
        #endregion

        #region 用户管理
        private void btn_AddUser_Click(object sender, EventArgs e)
        {
            string userName = tb_UserName.Text.Trim();
            string password = tb_Password.Text.Trim();
            string limitLevel = cb_LimitLevel.Text.Trim();
            string loginMode = cb_LoginMode.Text.Trim();
            string describe = tb_Describe.Text.Trim();

            if (string.IsNullOrEmpty(userName))
            {
                MessageBox.Show("添加用户失败：用户名为空！");
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("添加用户失败：密码为空！");
                return;
            }

            if (string.IsNullOrEmpty(limitLevel))
            {
                MessageBox.Show("添加用户失败：权限等级为空！");
                return;
            }

            if (string.IsNullOrEmpty(loginMode))
            {
                MessageBox.Show("添加用户失败：登录方式为空！");
                return;
            }

            if (string.IsNullOrEmpty(describe))
            {
                MessageBox.Show("添加用户失败：备注为空！");
                return;
            }

            UserInfoDataKit userInfoData = new UserInfoDataKit();
            userInfoData.UserName = userName;
            userInfoData.Password = password;
            userInfoData.LimitLevel = limitLevel;
            userInfoData.LoginMode = loginMode;
            userInfoData.CreatTime = DateTime.Now;
            userInfoData.Describe = describe;

            if (MysqlClient != null && MysqlClient.Connected())
            {
                bool ret = MysqlClient.InsertOrUpdateData("userinfotable", userInfoData.GetColsName(), userInfoData.GetObjectValue(),
                                                           new string[] { "用户名" }, new object[] { userName });
                if (ret)
                    MessageBox.Show("添加用户成功！");
                else
                    MessageBox.Show("添加用户失败！");
            }
            else
                MessageBox.Show("添加用户失败：Mysql未连接！");
        }

        private void btn_FindUser_Click(object sender, EventArgs e)
        {
            string userName = tb_UserName.Text.Trim();
            string password = tb_Password.Text.Trim();
            string limitLevel = cb_LimitLevel.Text.Trim();
            string loginMode = cb_LoginMode.Text.Trim();
            string describe = tb_Describe.Text.Trim();

            List<string> cols = new List<string>();
            List<object> vals = new List<object>();

            if (!string.IsNullOrEmpty(userName))
            {
                cols.Add("用户名");
                vals.Add(userName);
            }

            if (!string.IsNullOrEmpty(password))
            {
                cols.Add("密码");
                vals.Add(password);
            }

            if (!string.IsNullOrEmpty(limitLevel))
            {
                cols.Add("权限等级");
                vals.Add(limitLevel);
            }

            if (!string.IsNullOrEmpty(loginMode))
            {
                cols.Add("登录方式");
                vals.Add(loginMode);
            }

            if (!string.IsNullOrEmpty(describe))
            {
                cols.Add("备注");
                vals.Add(describe);
            }

            if (MysqlClient != null && MysqlClient.Connected())
            {
                List<object[]> selectData = new List<object[]>();
                bool ret = MysqlClient.SelectData("userinfotable", ref selectData, null,
                                                   cols.Count > 0 ? cols.ToArray() : null,
                                                   vals.Count > 0 ? vals.ToArray() : null);
                if (ret)
                {
                    dataView_UserInfo.Rows.Clear();
                    if (selectData.Count <= 0)
                    {
                        MessageBox.Show("查询用户结果为空！");
                        return;
                    }

                    for (int i = 0; i < selectData.Count; i++)
                    {
                        dataView_UserInfo.Rows.Add(selectData[i]);
                    }
                }
                else
                    MessageBox.Show("查询用户失败！");
            }
            else
                MessageBox.Show("查询用户失败：Mysql未连接！");
        }
        #endregion

        #region MES错误消息配置
        private void btn_AddErr_Click(object sender, EventArgs e)
        {
            string errCode = tb_ErrCode.Text.Trim();
            string errDescribe = tb_ErrDescribe.Text.Trim();
            string solution = tb_Solution.Text.Trim();

            if (string.IsNullOrEmpty(errCode))
            {
                MessageBox.Show("添加失败：返回代码为空！");
                return;
            }

            if (string.IsNullOrEmpty(errDescribe))
            {
                MessageBox.Show("添加失败：中文说明为空！");
                return;
            }

            if (string.IsNullOrEmpty(solution))
            {
                MessageBox.Show("添加失败：解决方案为空！");
                return;
            }

            ErrorInfoDataKit errorInfoData = new ErrorInfoDataKit();
            errorInfoData.ErrCode = errCode;
            errorInfoData.ErrDescribe = errDescribe;
            errorInfoData.Solution = solution;

            if (MysqlClient != null && MysqlClient.Connected())
            {
                bool ret = MysqlClient.InsertOrUpdateData("errorinfotable", errorInfoData.GetColsName(), errorInfoData.GetObjectValue(),
                                                           new string[] { "返回代码" }, new object[] { errCode });
                if (ret)
                    MessageBox.Show("添加成功！");
                else
                    MessageBox.Show("添加失败！");
            }
            else
                MessageBox.Show("添加失败：Mysql未连接！");
        }

        private void btn_ChangeErr_Click(object sender, EventArgs e)
        {
            string errCode = tb_ErrCode.Text.Trim();
            string errDescribe = tb_ErrDescribe.Text.Trim();
            string solution = tb_Solution.Text.Trim();

            if (string.IsNullOrEmpty(errCode))
            {
                MessageBox.Show("修改失败：返回代码为空！");
                return;
            }

            List<string> cols = new List<string>();
            List<object> vals = new List<object>();

            if (!string.IsNullOrEmpty(errDescribe))
            {
                cols.Add("中文说明");
                vals.Add(errDescribe);
            }

            if (!string.IsNullOrEmpty(solution))
            {
                cols.Add("解决方案");
                vals.Add(solution);
            }

            if (cols.Count == 0 || vals.Count == 0)
            {
                MessageBox.Show("修改失败：修改内容为空！");
                return;
            }

            if (MysqlClient != null && MysqlClient.Connected())
            {
                List<object[]> selectData = new List<object[]>();
                bool ret = MysqlClient.UpdateData("errorinfotable", cols.ToArray(), vals.ToArray(),
                                                   new string[] { "返回代码" }, new object[] { errCode });
                if (ret)
                    MessageBox.Show("修改成功！");
                else
                    MessageBox.Show("修改失败！");
            }
            else
                MessageBox.Show("修改失败：Mysql未连接！");
        }

        private void btn_DeleteErr_Click(object sender, EventArgs e)
        {
            string errCode = tb_ErrCode.Text.Trim();
            string errDescribe = tb_ErrDescribe.Text.Trim();
            string solution = tb_Solution.Text.Trim();

            List<string> cols = new List<string>();
            List<object> vals = new List<object>();

            if (!string.IsNullOrEmpty(errCode))
            {
                cols.Add("返回代码");
                vals.Add(errCode);
            }

            if (!string.IsNullOrEmpty(errDescribe))
            {
                cols.Add("中文说明");
                vals.Add(errDescribe);
            }

            if (!string.IsNullOrEmpty(solution))
            {
                cols.Add("解决方案");
                vals.Add(solution);
            }

            if (cols.Count == 0 || vals.Count == 0)
            {
                MessageBox.Show("删除失败：删除内容为空！");
                return;
            }

            if (MysqlClient != null && MysqlClient.Connected())
            {
                List<object[]> selectData = new List<object[]>();
                bool ret = MysqlClient.DeleteData("errorinfotable", cols.ToArray(), vals.ToArray());
                if (ret)
                    MessageBox.Show("删除成功！");
                else
                    MessageBox.Show("删除失败！");
            }
            else
                MessageBox.Show("删除失败：Mysql未连接！");
        }

        private void btn_FindErr_Click(object sender, EventArgs e)
        {
            string errCode = tb_ErrCode.Text.Trim();
            string errDescribe = tb_ErrDescribe.Text.Trim();
            string solution = tb_Solution.Text.Trim();

            List<string> cols = new List<string>();
            List<object> vals = new List<object>();

            if (!string.IsNullOrEmpty(errCode))
            {
                cols.Add("返回代码");
                vals.Add(errCode);
            }

            if (!string.IsNullOrEmpty(errDescribe))
            {
                cols.Add("中文说明");
                vals.Add(errDescribe);
            }

            if (!string.IsNullOrEmpty(solution))
            {
                cols.Add("解决方案");
                vals.Add(solution);
            }

            if (MysqlClient != null && MysqlClient.Connected())
            {
                List<object[]> selectData = new List<object[]>();
                bool ret = MysqlClient.SelectData("errorinfotable", ref selectData, null,
                                                   cols.Count > 0 ? cols.ToArray() : null,
                                                   vals.Count > 0 ? vals.ToArray() : null);
                if (ret)
                {
                    dataView_ErrorInfo.Rows.Clear();
                    if (selectData.Count <= 0)
                    {
                        MessageBox.Show("查询结果为空！");
                        return;
                    }

                    for (int i = 0; i < selectData.Count; i++)
                    {
                        dataView_ErrorInfo.Rows.Add(selectData[i]);
                    }
                }
                else
                    MessageBox.Show("查询失败！");
            }
            else
                MessageBox.Show("查询失败：Mysql未连接！");
        }

        private ErrorInfoDataKit FindErrorInfo(string errorCode)
        {
            ErrorInfoDataKit errorInfoData = null;

            if (MysqlClient != null && MysqlClient.Connected())
            {
                List<object[]> selectData = new List<object[]>();
                bool ret = MysqlClient.SelectData("errorinfotable", ref selectData, null,
                                                   new string[] { "返回代码" },
                                                   new object[] { errorCode });

                if (ret && selectData.Count > 0 && selectData[0].Length > 3)
                {
                    errorInfoData = new ErrorInfoDataKit();
                    errorInfoData.ErrCode = selectData[0][1].ToString();
                    errorInfoData.ErrDescribe = selectData[0][2].ToString();
                    errorInfoData.Solution = selectData[0][3].ToString();
                }
            }

            return errorInfoData;
        }
        #endregion

        #region 生产数据查询
        private void btn_FindProduct_Click(object sender, EventArgs e)
        {
            string startTime = dt_ProductStartTime.Text.Trim();
            string endTime = dt_ProductEndTime.Text.Trim();
            string mesState = cb_MesState.Text.Trim();
            string batteryCode = tb_BatteryCode.Text.Trim();

            List<string> condition = new List<string>();

            if (!string.IsNullOrEmpty(startTime))
            {
                condition.Add($"生产时间>='{startTime}'");
            }

            if (!string.IsNullOrEmpty(endTime))
            {
                condition.Add($"生产时间<='{endTime}'");
            }

            if (!string.IsNullOrEmpty(mesState))
            {
                condition.Add($"MES状态='{mesState}'");
            }

            if (!string.IsNullOrEmpty(batteryCode))
            {
                condition.Add($"电芯条码='{batteryCode}'");
            }

            if (MysqlClient != null && MysqlClient.Connected())
            {
                List<object[]> selectData = new List<object[]>();
                bool ret = MysqlClient.SelectData("productinfotable", ref selectData, null,
                                                   condition.Count > 0 ? condition.ToArray() : null, true);
                if (ret)
                {
                    dataView_ProductInfo.Rows.Clear();
                    if (selectData.Count <= 0)
                    {
                        MessageBox.Show("查询结果为空！");
                        return;
                    }

                    for (int i = 0; i < selectData.Count; i++)
                    {
                        dataView_ProductInfo.Rows.Add(selectData[i]);
                    }
                }
                else
                    MessageBox.Show("查询失败！");
            }
            else
                MessageBox.Show("查询失败：Mysql未连接！");
        }

        private string ProductDataExportPath;
        private void btn_ProductDataExport_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            //打开的文件选择对话框上的标题
            saveFileDialog.Title = "请选择文件";
            //设置文件类型
            saveFileDialog.Filter = "csv文件(*.csv)|*.csv";
            //保存对话框是否记忆上次打开的目录
            saveFileDialog.RestoreDirectory = true;

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string path = saveFileDialog.FileName;
                if (path.EndsWith("\\"))
                    path = path.Substring(0, path.Length - 1);

                ProductDataExportPath = path;

                Thread thread = new Thread(new ParameterizedThreadStart(DataExportFunc));
                thread.IsBackground = true;
                thread.Start(btn_ProductDataExport.Name);
            }
        }

        private void DataExportFunc(object buttonName)
        {
            string ButtonName = buttonName.ToString();
            string[] headTilte;
            string exportPath;
            GroupBox groupBox;
            DataGridView dataGridView;

            switch (ButtonName)
            {
                case nameof(btn_ProductDataExport):
                    {
                        ProductInfoDataKit productInfoDataKit = new ProductInfoDataKit();
                        headTilte = productInfoDataKit.GetColsName();
                        exportPath = ProductDataExportPath;
                        groupBox = groupBox19;
                        dataGridView = dataView_ProductInfo;
                    }
                    break;
                case nameof(btn_ParChangeExport):
                    {
                        EquipParChangeDataKit parChangeData = new EquipParChangeDataKit();
                        headTilte = parChangeData.GetColsName();
                        exportPath = ParChangeDataExportPath;
                        groupBox = groupBox14;
                        dataGridView = dataView_ParChangeInfo;
                    }
                    break;
                default:
                    headTilte = new string[0];
                    exportPath = "";
                    groupBox = new GroupBox();
                    dataGridView = new DataGridView();
                    break;
            }

            if (string.IsNullOrEmpty(exportPath))
            {
                MessageBox.Show("导出异常：导出路径为空！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (dataGridView.Rows.Count < 1)
            {
                MessageBox.Show("导出异常：导出数据量为0！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            //if (File.Exists(exportPath))
            //{
            //    if (MessageBox.Show("数据导出到的文件已存在，是否继续？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Information, 
            //        MessageBoxDefaultButton.Button1) == DialogResult.No)
            //        return;
            //}

            DateTime startTime = DateTime.Now;

            Invoke((EventHandler)delegate { groupBox.Enabled = false; });

            List<LogDataClass> DataList = new List<LogDataClass>();
            for (int i = 0; i < dataGridView.Rows.Count; i++)
            {
                DataGridViewRow row = dataGridView.Rows[i];
                string[] rowData = row.Cells.Cast<DataGridViewCell>().Skip(1).Select(cell => cell.Value.ToString()).ToArray();
                DataList.Add(new LogDataClass(true, rowData));
            }

            LogHelper logHelper = new LogHelper();
            logHelper.WriteToCSV(headTilte, exportPath, DataList);

            Invoke((EventHandler)delegate { groupBox.Enabled = true; });

            DateTime endTime = DateTime.Now;

            MessageBox.Show("导出成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //MessageBox.Show($"导出成功！耗时：{(endTime - startTime).TotalSeconds}s", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        #endregion

        #region 设备参数修改记录查询
        private void btn_FindParChange_Click(object sender, EventArgs e)
        {
            string startTime = dt_ParChangeStartTime.Text.Trim();
            string endTime = dt_ParChangeEndTime.Text.Trim();
            string parName = tb_EquipParName.Text.Trim();

            List<string> condition = new List<string>();

            if (!string.IsNullOrEmpty(startTime))
            {
                condition.Add($"修改时间>='{startTime}'");
            }

            if (!string.IsNullOrEmpty(endTime))
            {
                condition.Add($"修改时间<='{endTime}'");
            }

            if (!string.IsNullOrEmpty(parName))
            {
                condition.Add($"参数名称='{parName}'");
            }

            if (MysqlClient != null && MysqlClient.Connected())
            {
                //EquipParChangeDataKit parChangeData = new EquipParChangeDataKit();
                //parChangeData.EquipParName = "叠片层数";
                //parChangeData.ParOldValue = "54";
                //parChangeData.ParNewValue = "53";
                //parChangeData.ParChangeTime = DateTime.Now;
                //parChangeData.ParChangeUser = "开发者";

                //MysqlClient.InsertData("parchangeinfotable", parChangeData.GetColsName(), parChangeData.GetObjectValue());

                List<object[]> selectData = new List<object[]>();
                bool ret = MysqlClient.SelectData("parchangeinfotable", ref selectData, null,
                                                   condition.Count > 0 ? condition.ToArray() : null, true);
                if (ret)
                {
                    dataView_ParChangeInfo.Rows.Clear();
                    if (selectData.Count <= 0)
                    {
                        MessageBox.Show("查询结果为空！");
                        return;
                    }

                    for (int i = 0; i < selectData.Count; i++)
                    {
                        dataView_ParChangeInfo.Rows.Add(selectData[i]);
                    }
                }
                else
                    MessageBox.Show("查询失败！");
            }
            else
                MessageBox.Show("查询失败：Mysql未连接！");
        }

        private string ParChangeDataExportPath;
        private void btn_ParChangeExport_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            //打开的文件选择对话框上的标题
            saveFileDialog.Title = "请选择文件";
            //设置文件类型
            saveFileDialog.Filter = "csv文件(*.csv)|*.csv";
            //保存对话框是否记忆上次打开的目录
            saveFileDialog.RestoreDirectory = true;

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string path = saveFileDialog.FileName;
                if (path.EndsWith("\\"))
                    path = path.Substring(0, path.Length - 1);

                ParChangeDataExportPath = path;

                Thread thread = new Thread(new ParameterizedThreadStart(DataExportFunc));
                thread.IsBackground = true;
                thread.Start(btn_ParChangeExport.Name);
            }
        }
        #endregion

        #region 数据库备份
        private bool MysqlBackuped = true;
        public void MysqlBackupFunc()
        {
            try
            {
                if (MesParam.Instance.Mysqlinfo == null)
                {
                    ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                              AlarmInfoDataKit.MSG_LEVEL_ERROR, "数据库备份失败：mysql通讯信息为空!", "数据库备份");
                    return;
                }

                if (string.IsNullOrEmpty(MesParam.Instance.MysqldumpPath))
                {
                    ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                              AlarmInfoDataKit.MSG_LEVEL_ERROR, "数据库备份失败：mysqldump.exe路径为空!", "数据库备份");
                    return;
                }

                if (string.IsNullOrEmpty(MesParam.Instance.MysqlBackupPath))
                {
                    ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                              AlarmInfoDataKit.MSG_LEVEL_ERROR, "数据库备份失败：备份路径为空!", "数据库备份");
                    return;
                }

                if (string.IsNullOrEmpty(MesParam.Instance.MysqlBackupName))
                {
                    ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                              AlarmInfoDataKit.MSG_LEVEL_ERROR, "数据库备份失败：备份文件名为空!", "数据库备份");
                    return;
                }

                string backupName = MesParam.Instance.MysqlBackupName + DateTime.Now.ToString("yyyyMMdd") + ".sql";
                string mysqldumpPath = Path.GetDirectoryName(MesParam.Instance.MysqldumpPath);
                string backupPath = MesParam.Instance.MysqlBackupPath + "\\" + backupName;

                bool backupResult = MysqlModule.BackupDatabase(mysqldumpPath, MesParam.Instance.Mysqlinfo, backupPath);
                if (backupResult)
                {
                    string[] files = Directory.GetFiles(MesParam.Instance.MysqlBackupPath);
                    for (int i = 0; i < files.Length; i++)
                    {
                        if (files[i] != backupPath)
                            File.Delete(files[i]);
                    }

                    MesParam.Instance.LastBackupTime = DateTime.Now;
                    MesParam.Instance.SaveParam();

                    ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                              AlarmInfoDataKit.MSG_LEVEL_INFO, "数据库备份成功！", "数据库备份");
                }
                else
                {
                    ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                              AlarmInfoDataKit.MSG_LEVEL_ERROR, "数据库备份失败！", "数据库备份");
                }
            }
            catch (Exception ex)
            {
                ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                          AlarmInfoDataKit.MSG_LEVEL_ERROR, "数据库备份失败:" + ex.Message, "数据库备份");
            }
            finally
            {
                MysqlBackuped = true;
            }
        }
        #endregion

        #region 统计详情
        private StatisticsDataKit_Battery[] StatisticsData_Battery;
        private StatisticsResult ResultStatisticsData;

        private Queue<StatisticsResult> StatisticsQueue;
        private AutoResetEvent StatisticsEvent;
        private object StatisticsLock;
        private Thread StatisticsThread;

        private AutoResetEvent StatisticsDisplayEvent = new AutoResetEvent(false);
        private Thread StatisticsDisplayThread;

        private int lasttypeIndex = -999;
        private TimeSpan lastStartTime;
        private TimeSpan lastEndTime;
        private int lastshiftIndex = -999;
        private int numPerPage;           //每页显示的行数
        private int curNum;               //当前显示的行数
        private int curPage;              //当前显示的页数
        private int lastPage = -1;        //上次显示的页数
        private int totalPage;            //显示的总页数
        private int lastTotalPage = -1;   //上次的总页数
        private object StatisticsDetailsLock;
        private StatisticsInfo[] StatisticsInfos;

        private void ReceiveStatisticsData(StatisticsResult data)
        {
            lock (StatisticsLock)
            {
                StatisticsQueue.Enqueue(data);
            }
            StatisticsEvent.Set();
        }

        private void StatisticsFunc()
        {
            while (IsAlive)
            {
                try
                {
                    StatisticsEvent.WaitOne();
                    if (!IsAlive) return;

                    lock (StatisticsLock)
                    {
                        if (StatisticsQueue.Count == 0)
                            continue;

                        ResultStatisticsData.Init();
                        ResultStatisticsData = StatisticsQueue.Dequeue();

                        if (StatisticsQueue.Count > 0)
                            StatisticsEvent.Set();
                    }

                    StatisticsData_Battery[0].StatisticsCalc(ResultStatisticsData);
                    StatisticsData_Battery[PublicVar.Instance.DayOrNigntIndex].StatisticsCalc(ResultStatisticsData);

                    UpdateStatistics();
                }
                catch (Exception ex)
                {
                    string source;
                    int index = ex.StackTrace.IndexOf("\r");
                    if (index != -1)
                        source = ex.StackTrace.Substring(0, index);
                    else
                        source = ex.StackTrace;

                    ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                              AlarmInfoDataKit.MSG_LEVEL_ERROR,
                                              ex.Message + ":" + source,
                                              source);
                }
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex == 2)
            {
                isKillDisplay = false;

                StatisticsDisplayThread = new Thread(new ThreadStart(StatisticsDisplayFunc)) { IsBackground = true };
                StatisticsDisplayThread.Start();

                StatisticsDisplayEvent.Set();
            }
            else
            {
                isKillDisplay = true;
                StatisticsDisplayEvent.Set();
            }
        }

        private bool isKillDisplay = false;
        private int shiftIndex = -1;
        private int typeIndex = -1;
        private TimeSpan StartTime;
        private TimeSpan EndTime;

        private void cb_DayOrNignt_SelectedIndexChanged(object sender, EventArgs e)
        {
            shiftIndex = cb_DayOrNignt.SelectedIndex;

            cb_SelectType.Items.Clear();
            cb_SelectType.Items.AddRange(StatisticsData_Battery[shiftIndex].GetStatisticsNames());

            if (cb_SelectType.Items.Count > 0)
                cb_SelectType.SelectedIndex = 0;

            //StatisticsDisplayEvent.Set();
        }

        private void btn_Clear_Click(object sender, EventArgs e)
        {
            int index = cb_DayOrNignt.SelectedIndex;
            if (index != -1)
            {
                if (MessageBox.Show("确定清零当前统计吗？", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
                {
                    StatisticsData_Battery[index].Clear();
                    UpdateStatistics();

                    for (int i = 0; i < StatisticsData_Battery.Length; i++)
                        StatisticsData_Battery[i].SaveXml(StatisticsData_Battery[i].GetXMLPath());
                }

                ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                          AlarmInfoDataKit.MSG_LEVEL_INFO,
                                          $"清零电芯产量统计_{cb_DayOrNignt.SelectedItem}统计数据。", "电芯产量统计界面");
            }
        }

        private void btn_ClearAll_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确定清零所有统计吗？", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
            {
                for (int i = 0; i < StatisticsData_Battery.Length; i++)
                {
                    StatisticsData_Battery[i].Clear();
                    StatisticsData_Battery[i].SaveXml(StatisticsData_Battery[i].GetXMLPath());
                }

                UpdateStatistics();
                ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                          AlarmInfoDataKit.MSG_LEVEL_INFO,
                                          $"清零所有电芯产量统计数据。", "电芯产量统计界面");
            }
        }

        public string[] SelectTypes;
        private void cb_SelectType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cb_SelectType.SelectedIndex == -1)
                return;

            typeIndex = cb_SelectType.SelectedIndex;

            string selectType = cb_SelectType.SelectedItem.ToString();
            switch (selectType)
            {
                case "总计":
                case "白班":
                case "夜班":
                    SelectTypes = new string[] { NGReason_Battery.BatteryAlignNG_C,
                                                 NGReason_Battery.BatteryAlignNG_D,
                                                 NGReason_Battery.BatteryAlignNG_E,
                                                 NGReason_Battery.BatteryShortNG_C,
                                                 NGReason_Battery.BatteryShortNG_D,
                                                 NGReason_Battery.BatteryShortNG_E,
                                                 NGReason_Battery.BatteryWeighNG_C,
                                                 NGReason_Battery.BatteryWeighNG_D,
                                                 NGReason_Battery.BatteryWeighNG_E };
                    break;
                case "C工位产量总计":
                    SelectTypes = new string[] { NGReason_Battery.BatteryAlignNG_C,
                                                 NGReason_Battery.BatteryShortNG_C,
                                                 NGReason_Battery.BatteryWeighNG_C };
                    break;
                case "D工位产量总计":
                    SelectTypes = new string[] { NGReason_Battery.BatteryAlignNG_D,
                                                 NGReason_Battery.BatteryShortNG_D,
                                                 NGReason_Battery.BatteryWeighNG_D };
                    break;
                case "E工位产量总计":
                    SelectTypes = new string[] { NGReason_Battery.BatteryAlignNG_E,
                                                 NGReason_Battery.BatteryShortNG_E,
                                                 NGReason_Battery.BatteryWeighNG_E };
                    break;
                default:
                    SelectTypes = new string[] { selectType + "NG" };
                    break;
            }

            StatisticsDisplayEvent.Set();
        }

        private void btn_TimeFilter_Click(object sender, EventArgs e)
        {
            StatisticsDisplayEvent.Set();
        }

        private void UpdateStatistics()
        {
            StatisticsDisplayEvent.Set();
        }

        private void StatisticsDisplayFunc()
        {
            while (!isKillDisplay)
            {
                try
                {
                    StatisticsDisplayEvent.WaitOne();
                    if (isKillDisplay) return;

                    if (shiftIndex != -1)
                    {
                        #region 统计部分
                        string[] values = StatisticsData_Battery[shiftIndex].GetValue();
                        if (values != null)
                        {
                            int rowCount = dataGridView4.Rows.Count;
                            int valCount = values.Length;
                            if (rowCount > valCount)
                            {
                                for (int i = rowCount - 1; i > valCount - 1; i--)
                                    Invoke((EventHandler)delegate { dataGridView4.Rows.RemoveAt(i); });
                            }
                            else if (rowCount < valCount)
                            {
                                Invoke((EventHandler)delegate { dataGridView4.Rows.Add(valCount - rowCount); });
                            }

                            for (int i = 0; i < valCount; i++)
                            {
                                if (isKillDisplay) return;

                                string[] cell = values[i].Split(',');
                                int colCount = dataGridView4.Rows[i].Cells.Count;

                                for (int j = 0; j < colCount; j++)
                                {
                                    if (j < cell.Length)
                                        dataGridView4.Rows[i].Cells[j].Value = cell[j];
                                    else
                                        dataGridView4.Rows[i].Cells[j].Value = null;
                                }
                            }
                        }
                        #endregion

                        #region 详情部分

                        lock (StatisticsDetailsLock)
                        {
                            if (lastshiftIndex != shiftIndex)
                            {
                                curNum = 0;
                                curPage = 0;
                                lastPage = -1;
                                totalPage = 0;
                                lastTotalPage = -1;
                            }

                            StartTime = dt_Start.Value.TimeOfDay;
                            EndTime = dt_End.Value.TimeOfDay;

                            StatisticsInfos = StatisticsData_Battery[shiftIndex].GetDetailsInfo();
                            StatisticsInfos = StatisticsInfos.Where(x => SelectTypes.Contains(x.Reason)).ToArray();
                            StatisticsInfos = StatisticsInfos.Where(x => x.Date.TimeOfDay >= StartTime &&
                                                                         x.Date.TimeOfDay <= EndTime).ToArray();

                            InitPage(StatisticsInfos.Length);
                            UpdatePage(StatisticsInfos);
                        }

                        #endregion

                        lastshiftIndex = shiftIndex;
                        lasttypeIndex = typeIndex;
                        lastStartTime = StartTime;
                        lastEndTime = EndTime;
                    }
                }
                catch (Exception ex)
                {
                    string source;
                    int index = ex.StackTrace.IndexOf("\r");
                    if (index != -1)
                        source = ex.StackTrace.Substring(0, index);
                    else
                        source = ex.StackTrace;

                    ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                              AlarmInfoDataKit.MSG_LEVEL_ERROR,
                                              ex.Message + ":" + source,
                                              source);
                }
            }
        }

        private void NavigatorEnable()
        {
            navigator_MoveFirst.Enabled = true;
            navigator_MovePrevious.Enabled = true;
            navigator_JumpTo.Enabled = true;
            navigator_MoveNext.Enabled = true;
            navigator_MoveLast.Enabled = true;
            navigator_Position.Enabled = true;
        }

        private void InitPage(int count)
        {
            numPerPage = (dgv_Details.Height - dgv_Details.ColumnHeadersHeight) / dgv_Details.RowTemplate.Height;

            totalPage = count / numPerPage;
            if (count % numPerPage != 0) totalPage++;

            if (curPage < 1 || curPage > totalPage)
                curPage = totalPage;

            if (lastTotalPage != totalPage)
            {
                lastTotalPage = totalPage;
                if (curPage >= totalPage - 1)
                    curPage = totalPage;
            }

            Invoke((EventHandler)delegate { navigator_Count.Text = "/ {" + totalPage + "}"; });
        }

        private void UpdatePage(StatisticsInfo[] values, bool refresh = true)
        {
            if (values == null || values.Length == 0)
            {
                Invoke((EventHandler)delegate { dgv_Details.Rows.Clear(); });
                return;
            }

            try
            {
                if (lastPage == curPage && lastPage != totalPage && lasttypeIndex == typeIndex && lastStartTime == StartTime && lastEndTime == EndTime) return;

                int startIndex = curPage > 0 ? (curPage - 1) * numPerPage : 0;
                int endIndex = curPage * numPerPage;
                if (endIndex > values.Length)
                    endIndex = values.Length;

                if (refresh && (lastPage != totalPage || lastPage != curPage || lasttypeIndex != typeIndex || lastStartTime != StartTime || lastEndTime != EndTime))
                {
                    Invoke((EventHandler)delegate { dgv_Details.Rows.Clear(); });
                    curNum = 0;
                }
                else
                {
                    if (curNum >= numPerPage)
                    {
                        Invoke((EventHandler)delegate { dgv_Details.Rows.Clear(); });
                        curNum = 0;
                    }

                    startIndex += curNum;
                }

                lastPage = curPage;

                for (int i = startIndex; i < endIndex; i++)
                {
                    if (isKillDisplay) return;

                    Invoke((EventHandler)delegate
                    {
                        string[] cell = values[i].GetValue();
                        if (cell.Length == dgv_Details.ColumnCount)
                            dgv_Details.Rows.Add(cell);
                    });

                    curNum++;
                }

                Invoke((EventHandler)delegate { navigator_Position.Text = curPage.ToString(); });
            }
            catch (Exception)
            {

            }
        }

        private void navigator_MoveFirst_Click(object sender, EventArgs e)
        {
            if (curPage <= 1) return;
            if (shiftIndex == -1) return;
            if (StatisticsInfos == null) return;

            lock (StatisticsDetailsLock)
            {
                curPage = 1;
                UpdatePage(StatisticsInfos);
            }
        }

        private void navigator_MovePrevious_Click(object sender, EventArgs e)
        {
            if (curPage <= 1) return;
            if (shiftIndex == -1) return;
            if (StatisticsInfos == null) return;

            lock (StatisticsDetailsLock)
            {
                curPage--;
                UpdatePage(StatisticsInfos);
            }
        }

        private void navigator_MoveNext_Click(object sender, EventArgs e)
        {
            if (curPage >= totalPage) return;
            if (shiftIndex == -1) return;
            if (StatisticsInfos == null) return;

            lock (StatisticsDetailsLock)
            {
                curPage++;
                UpdatePage(StatisticsInfos);
            }
        }

        private void navigator_MoveLast_Click(object sender, EventArgs e)
        {
            if (curPage >= totalPage) return;
            if (shiftIndex == -1) return;
            if (StatisticsInfos == null) return;

            lock (StatisticsDetailsLock)
            {
                curPage = totalPage;
                UpdatePage(StatisticsInfos);
            }
        }

        private void navigator_JumpTo_Click(object sender, EventArgs e)
        {
            if (shiftIndex == -1) return;
            if (StatisticsInfos == null) return;

            bool flag = int.TryParse(navigator_Position.Text, out int index);
            if (!flag) return;

            if (index < 1 || index > totalPage)
            {
                MessageBox.Show("跳转页数超出页数范围");
                return;
            }

            lock (StatisticsDetailsLock)
            {
                curPage = index;
                UpdatePage(StatisticsInfos);
            }
        }
        #endregion

        #region MES流程
        private void MesMonitorFunc()
        {
            int LastEquipState = -1;
            DateTime LastUploadStateTime = DateTime.Now;

            ObtainProcessParData = new ObtainProcessParDataKit();
            ObtainProcessParData = ObtainProcessParData.LoadIni(ObtainProcessParPath, "ObtainProcessParData");

            while (IsAlive)
            {
                try
                {
                    #region 设备状态上传
                    if (MesParam.Instance.OnlineState)
                    {
                        if (MesParam.Instance.EquipState != LastEquipState ||
                           (DateTime.Now - LastUploadStateTime).TotalSeconds > MesParam.Instance.UploadStateTimeSpan)
                        {
                            LastUploadStateTime = DateTime.Now;
                            LastEquipState = MesParam.Instance.EquipState;

                            MachStatusReportDataKit machStatusReportData = new MachStatusReportDataKit();
                            machStatusReportData.eventType = "E";
                            machStatusReportData.factoryNo = MesParam.Instance.FactoryNo;
                            machStatusReportData.workShopSection = MesParam.Instance.WorkShopSection;
                            machStatusReportData.lineName = MesParam.Instance.LineName;
                            machStatusReportData.transId = MesClient.GetMesTransId();
                            machStatusReportData.eventTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                            machStatusReportData.eventUser = string.IsNullOrEmpty(MesParam.Instance.OperateName) ?
                                                             MesParam.Instance.MachineNo : MesParam.Instance.OperateName;
                            machStatusReportData.machineNo = MesParam.Instance.MachineNo;
                            machStatusReportData.status = LastEquipState.ToString();

                            MesResponseDataKit mesResponse = MesClient.MachStatusReport(machStatusReportData);

                            //if (mesResult.resultCode != "0")
                            //    ErrorInfoDataKit errorInfoData = FindErrorInfo(mesResult.resultMsg);
                        }
                    }
                    #endregion

                    #region 设备报警上传
                    if (MesParam.Instance.OnlineState)
                    {
                        if (EquipAlarmDataList.Count > 0)
                        {
                            EquipAlarmDataKit[] equipAlarmDatas;
                            lock (EquipAlarmLock)
                            {
                                equipAlarmDatas = new EquipAlarmDataKit[EquipAlarmDataList.Count];
                                EquipAlarmDataList.CopyTo(equipAlarmDatas);
                                EquipAlarmDataList.Clear();
                            }

                            for (int i = 0; i < equipAlarmDatas.Length; i++)
                            {
                                MachAlarmReportDataKit machAlarmReportData = new MachAlarmReportDataKit();
                                machAlarmReportData.eventType = "E";
                                machAlarmReportData.factoryNo = MesParam.Instance.FactoryNo;
                                machAlarmReportData.workShopSection = MesParam.Instance.WorkShopSection;
                                machAlarmReportData.lineName = MesParam.Instance.LineName;
                                machAlarmReportData.transId = MesClient.GetMesTransId();
                                machAlarmReportData.eventTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                                machAlarmReportData.eventUser = string.IsNullOrEmpty(MesParam.Instance.OperateName) ?
                                                                MesParam.Instance.MachineNo : MesParam.Instance.OperateName;
                                machAlarmReportData.machineNo = MesParam.Instance.MachineNo;

                                machAlarmReportData.alarmList = new List<MachAlarmMapDataKit>();
                                for (int k = 0; k < equipAlarmDatas[i].AlarmDetailDataList.Count; k++)
                                {
                                    MachAlarmMapDataKit machAlarmMapData = new MachAlarmMapDataKit();
                                    machAlarmMapData.alarmCode = equipAlarmDatas[i].AlarmDetailDataList[k].Address;
                                    machAlarmMapData.status = equipAlarmDatas[i].AlarmDetailDataList[k].IsRiseEdge ? "1" : "2";

                                    machAlarmReportData.alarmList.Add(machAlarmMapData);
                                }

                                MesResponseDataKit mesResponse = MesClient.MachAlarmReport(machAlarmReportData);
                            }
                        }
                    }
                    #endregion

                    #region 设备下料、零部件下机、零部件寿命上传
                    if (EquipUnloadDataList.Count > 0)
                    {
                        EquipUnloadDataKit[] equipUnloadDatas;
                        lock (UnloadSignalLock)
                        {
                            equipUnloadDatas = new EquipUnloadDataKit[EquipUnloadDataList.Count];
                            EquipUnloadDataList.CopyTo(equipUnloadDatas);
                            EquipUnloadDataList.Clear();
                        }

                        for (int i = 0; i < equipUnloadDatas.Length; i++)
                        {
                            bool unloadResult = true;

                            bool codeOnlineFlag = false;
                            switch (equipUnloadDatas[i].ScanType)
                            {
                                case EScanType.AnoCoil:
                                    codeOnlineFlag = MesParam.Instance.AnoCoilCodeOnlineFlag;
                                    break;
                                case EScanType.AnoCoil2:
                                    codeOnlineFlag = MesParam.Instance.AnoCoil2CodeOnlineFlag;
                                    break;
                                case EScanType.CatCoil:
                                    codeOnlineFlag = MesParam.Instance.CatCoilCodeOnlineFlag;
                                    break;
                                case EScanType.CatCoil2:
                                    codeOnlineFlag = MesParam.Instance.CatCoil2CodeOnlineFlag;
                                    break;
                                case EScanType.C_Sepa:
                                    codeOnlineFlag = MesParam.Instance.C_SepaCodeOnlineFlag;
                                    break;
                                case EScanType.C_Sepa2:
                                    codeOnlineFlag = MesParam.Instance.C_Sepa2CodeOnlineFlag;
                                    break;
                                case EScanType.D_Sepa:
                                    codeOnlineFlag = MesParam.Instance.D_SepaCodeOnlineFlag;
                                    break;
                                case EScanType.D_Sepa2:
                                    codeOnlineFlag = MesParam.Instance.D_Sepa2CodeOnlineFlag;
                                    break;
                                case EScanType.E_Sepa:
                                    codeOnlineFlag = MesParam.Instance.E_SepaCodeOnlineFlag;
                                    break;
                                case EScanType.E_Sepa2:
                                    codeOnlineFlag = MesParam.Instance.E_Sepa2CodeOnlineFlag;
                                    break;
                                case EScanType.C_Tape:
                                    codeOnlineFlag = MesParam.Instance.C_TapeCodeOnlineFlag;
                                    break;
                                case EScanType.C_Tape2:
                                    codeOnlineFlag = MesParam.Instance.C_Tape2CodeOnlineFlag;
                                    break;
                                case EScanType.D_Tape:
                                    codeOnlineFlag = MesParam.Instance.D_TapeCodeOnlineFlag;
                                    break;
                                case EScanType.D_Tape2:
                                    codeOnlineFlag = MesParam.Instance.D_Tape2CodeOnlineFlag;
                                    break;
                                case EScanType.E_Tape:
                                    codeOnlineFlag = MesParam.Instance.E_TapeCodeOnlineFlag;
                                    break;
                                case EScanType.E_Tape2:
                                    codeOnlineFlag = MesParam.Instance.E_Tape2CodeOnlineFlag;
                                    break;
                                case EScanType.AnoTabCut:
                                    codeOnlineFlag = MesParam.Instance.AnoTabCutCodeOnlineFlag;
                                    break;
                                case EScanType.AnoElecCut:
                                    codeOnlineFlag = MesParam.Instance.AnoElecCutCodeOnlineFlag;
                                    break;
                                case EScanType.CatTabCut:
                                    codeOnlineFlag = MesParam.Instance.CatTabCutCodeOnlineFlag;
                                    break;
                                case EScanType.CatElecCut:
                                    codeOnlineFlag = MesParam.Instance.CatElecCutCodeOnlineFlag;
                                    break;
                                case EScanType.C_SepaCut:
                                    codeOnlineFlag = MesParam.Instance.C_SepaCutCodeOnlineFlag;
                                    break;
                                case EScanType.D_SepaCut:
                                    codeOnlineFlag = MesParam.Instance.D_SepaCutCodeOnlineFlag;
                                    break;
                                case EScanType.E_SepaCut:
                                    codeOnlineFlag = MesParam.Instance.E_SepaCutCodeOnlineFlag;
                                    break;
                                case EScanType.CodeTapeCut:
                                    codeOnlineFlag = MesParam.Instance.CodeTapeCutCodeOnlineFlag;
                                    break;
                                case EScanType.None:
                                default:
                                    break;
                            }

                            //离线时上料/机的条码在在线时下料/机跳过mes校验
                            if (((equipUnloadDatas[i].DataType == 0 || equipUnloadDatas[i].DataType == 1) && codeOnlineFlag) ||
                                equipUnloadDatas[i].DataType == 2)
                            {
                                if (MesParam.Instance.OnlineState)
                                {
                                    MesResponseDataKit mesResponse;
                                    if (equipUnloadDatas[i].DataType == 0)
                                    {
                                        UnloadReportDataKit unloadReportData = new UnloadReportDataKit();
                                        unloadReportData.eventType = "E";
                                        unloadReportData.factoryNo = MesParam.Instance.FactoryNo;
                                        unloadReportData.workShopSection = MesParam.Instance.WorkShopSection;
                                        unloadReportData.lineName = MesParam.Instance.LineName;
                                        unloadReportData.transId = MesClient.GetMesTransId();
                                        unloadReportData.eventTime = equipUnloadDatas[i].Time.ToString("yyyy-MM-dd HH:mm:ss");
                                        unloadReportData.eventUser = string.IsNullOrEmpty(MesParam.Instance.OperateName) ?
                                                                     MesParam.Instance.MachineNo : MesParam.Instance.OperateName;
                                        unloadReportData.machineNo = MesParam.Instance.MachineNo;
                                        unloadReportData.labelno = equipUnloadDatas[i].Code;
                                        unloadReportData.remainingQty = equipUnloadDatas[i].Qty;

                                        if (double.TryParse(unloadReportData.remainingQty, out double qty) && qty > 0)
                                            unloadReportData.isconsumption = "2";
                                        else
                                            unloadReportData.isconsumption = "1";

                                        mesResponse = MesClient.UnloadReport(unloadReportData);
                                    }
                                    else if (equipUnloadDatas[i].DataType == 1)
                                    {
                                        ComponentRemovalDataKit componentRemovalData = new ComponentRemovalDataKit();
                                        componentRemovalData.eventType = "E";
                                        componentRemovalData.factoryNo = MesParam.Instance.FactoryNo;
                                        componentRemovalData.workShopSection = MesParam.Instance.WorkShopSection;
                                        componentRemovalData.lineName = MesParam.Instance.LineName;
                                        componentRemovalData.transId = MesClient.GetMesTransId();
                                        componentRemovalData.eventTime = equipUnloadDatas[i].Time.ToString("yyyy-MM-dd HH:mm:ss");
                                        componentRemovalData.eventUser = string.IsNullOrEmpty(MesParam.Instance.OperateName) ?
                                                                         MesParam.Instance.MachineNo : MesParam.Instance.OperateName;
                                        componentRemovalData.machineNo = MesParam.Instance.MachineNo;

                                        CompRemovalMapDataKit compRemovalMapData = new CompRemovalMapDataKit();
                                        compRemovalMapData.location = "NA";
                                        compRemovalMapData.partsNo = equipUnloadDatas[i].Code;
                                        compRemovalMapData.status = equipUnloadDatas[i].Qty;

                                        componentRemovalData.partsNoList = new List<CompRemovalMapDataKit>();
                                        componentRemovalData.partsNoList.Add(compRemovalMapData);

                                        mesResponse = MesClient.ComponentRemoval(componentRemovalData);
                                    }
                                    else
                                    {
                                        ToolingUsageDataKit toolingUsageData = new ToolingUsageDataKit();
                                        toolingUsageData.eventType = "E";
                                        toolingUsageData.factoryNo = MesParam.Instance.FactoryNo;
                                        toolingUsageData.workShopSection = MesParam.Instance.WorkShopSection;
                                        toolingUsageData.lineName = MesParam.Instance.LineName;
                                        toolingUsageData.transId = MesClient.GetMesTransId();
                                        toolingUsageData.eventTime = equipUnloadDatas[i].Time.ToString("yyyy-MM-dd HH:mm:ss");
                                        toolingUsageData.eventUser = string.IsNullOrEmpty(MesParam.Instance.OperateName) ?
                                                                     MesParam.Instance.MachineNo : MesParam.Instance.OperateName;
                                        toolingUsageData.machineNo = MesParam.Instance.MachineNo;

                                        ToolingUsageMapDataKit toolingUsageMapData = new ToolingUsageMapDataKit();
                                        toolingUsageMapData.partsNo = equipUnloadDatas[i].Code;
                                        toolingUsageMapData.useTimes = equipUnloadDatas[i].Qty;

                                        toolingUsageData.partsNoList = new List<ToolingUsageMapDataKit>();
                                        toolingUsageData.partsNoList.Add(toolingUsageMapData);

                                        mesResponse = MesClient.ToolingUsage(toolingUsageData);
                                    }

                                    if (MesParam.Instance.ProductionMode != 3)
                                    {
                                        if (mesResponse == null || mesResponse.resultCode != "0")
                                            unloadResult = false;
                                    }
                                }
                            }

                            if (equipUnloadDatas[i].DataType == 0)
                            {
                                ComUnit_ScanSignal comUnit_Scan = ScanUnitArr.Where(x => x.ScanType == equipUnloadDatas[i].ScanType).FirstOrDefault();

                                if (comUnit_Scan != null)
                                    ComEndPort_Signal.AddExecuteUnit((comUnit_Scan, unloadResult ? "1" : "2", null));

                                //if (UnloadReportUnit != null)
                                //    ComEndPort_Signal.AddExecuteUnit((UnloadReportUnit, unloadResult ? "1" : "2", null));
                            }
                            else if (equipUnloadDatas[i].DataType == 1)
                            {
                                ComUnit_CompInstall comUnit_Comp = CompUnitArr.Where(x => x.ScanType == equipUnloadDatas[i].ScanType).FirstOrDefault();

                                if (comUnit_Comp != null)
                                    ComEndPort_Signal.AddExecuteUnit((comUnit_Comp, unloadResult ? "1" : "2", null));

                                //if (CompRemovalUnit != null)
                                //    ComEndPort_Signal.AddExecuteUnit((CompRemovalUnit, unloadResult ? "1" : "2", null));

                                if (unloadResult)
                                {
                                    if (MesParam.Instance.ToolingUsageDict.ContainsKey(equipUnloadDatas[i].ScanType))
                                    {
                                        if (!MesParam.Instance.ToolingUsageDict[equipUnloadDatas[i].ScanType])
                                            MesParam.Instance.ToolingUsageDict[equipUnloadDatas[i].ScanType] = false;
                                    }
                                }
                            }

                            if (unloadResult && (equipUnloadDatas[i].DataType == 0 || equipUnloadDatas[i].DataType == 1))
                            {
                                switch (equipUnloadDatas[i].ScanType)
                                {
                                    case EScanType.AnoCoil:
                                        Invoke((EventHandler)delegate { tb_AnoCoilShow.Text = ""; });
                                        MesParam.Instance.AnoCoilCode = "";
                                        break;
                                    case EScanType.AnoCoil2:
                                        Invoke((EventHandler)delegate { tb_AnoCoil2Show.Text = ""; });
                                        MesParam.Instance.AnoCoil2Code = "";
                                        break;
                                    case EScanType.CatCoil:
                                        Invoke((EventHandler)delegate { tb_CatCoilShow.Text = ""; });
                                        MesParam.Instance.CatCoilCode = "";
                                        break;
                                    case EScanType.CatCoil2:
                                        Invoke((EventHandler)delegate { tb_CatCoil2Show.Text = ""; });
                                        MesParam.Instance.CatCoil2Code = "";
                                        break;
                                    case EScanType.C_Sepa:
                                        Invoke((EventHandler)delegate { tb_C_SepaShow.Text = ""; });
                                        MesParam.Instance.C_SepaCode = "";
                                        break;
                                    case EScanType.C_Sepa2:
                                        Invoke((EventHandler)delegate { tb_C_Sepa2Show.Text = ""; });
                                        MesParam.Instance.C_Sepa2Code = "";
                                        break;
                                    case EScanType.D_Sepa:
                                        Invoke((EventHandler)delegate { tb_D_SepaShow.Text = ""; });
                                        MesParam.Instance.D_SepaCode = "";
                                        break;
                                    case EScanType.D_Sepa2:
                                        Invoke((EventHandler)delegate { tb_D_Sepa2Show.Text = ""; });
                                        MesParam.Instance.D_Sepa2Code = "";
                                        break;
                                    case EScanType.E_Sepa:
                                        Invoke((EventHandler)delegate { tb_E_SepaShow.Text = ""; });
                                        MesParam.Instance.E_SepaCode = "";
                                        break;
                                    case EScanType.E_Sepa2:
                                        Invoke((EventHandler)delegate { tb_E_Sepa2Show.Text = ""; });
                                        MesParam.Instance.E_Sepa2Code = "";
                                        break;
                                    case EScanType.C_Tape:
                                        Invoke((EventHandler)delegate { tb_C_TapeShow.Text = ""; });
                                        MesParam.Instance.C_TapeCode = "";
                                        break;
                                    case EScanType.C_Tape2:
                                        Invoke((EventHandler)delegate { tb_C_Tape2Show.Text = ""; });
                                        MesParam.Instance.C_Tape2Code = "";
                                        break;
                                    case EScanType.D_Tape:
                                        Invoke((EventHandler)delegate { tb_D_TapeShow.Text = ""; });
                                        MesParam.Instance.D_TapeCode = "";
                                        break;
                                    case EScanType.D_Tape2:
                                        Invoke((EventHandler)delegate { tb_D_Tape2Show.Text = ""; });
                                        MesParam.Instance.D_Tape2Code = "";
                                        break;
                                    case EScanType.E_Tape:
                                        Invoke((EventHandler)delegate { tb_E_TapeShow.Text = ""; });
                                        MesParam.Instance.E_TapeCode = "";
                                        break;
                                    case EScanType.E_Tape2:
                                        Invoke((EventHandler)delegate { tb_E_Tape2Show.Text = ""; });
                                        MesParam.Instance.E_Tape2Code = "";
                                        break;
                                    case EScanType.AnoTabCut:
                                        Invoke((EventHandler)delegate { tb_AnoTabCutShow.Text = ""; });
                                        MesParam.Instance.AnoTabCutCode = "";
                                        break;
                                    case EScanType.AnoElecCut:
                                        Invoke((EventHandler)delegate { tb_AnoElecCutShow.Text = ""; });
                                        MesParam.Instance.AnoElecCutCode = "";
                                        break;
                                    case EScanType.CatTabCut:
                                        Invoke((EventHandler)delegate { tb_CatTabCutShow.Text = ""; });
                                        MesParam.Instance.CatTabCutCode = "";
                                        break;
                                    case EScanType.CatElecCut:
                                        Invoke((EventHandler)delegate { tb_CatElecCutShow.Text = ""; });
                                        MesParam.Instance.CatElecCutCode = "";
                                        break;
                                    case EScanType.C_SepaCut:
                                        Invoke((EventHandler)delegate { tb_C_SepaCutShow.Text = ""; });
                                        MesParam.Instance.C_SepaCutCode = "";
                                        break;
                                    case EScanType.D_SepaCut:
                                        Invoke((EventHandler)delegate { tb_D_SepaCutShow.Text = ""; });
                                        MesParam.Instance.D_SepaCutCode = "";
                                        break;
                                    case EScanType.E_SepaCut:
                                        Invoke((EventHandler)delegate { tb_E_SepaCutShow.Text = ""; });
                                        MesParam.Instance.E_SepaCutCode = "";
                                        break;
                                    case EScanType.CodeTapeCut:
                                        Invoke((EventHandler)delegate { tb_CodeTapeCutShow.Text = ""; });
                                        MesParam.Instance.CodeTapeCutCode = "";
                                        break;
                                    case EScanType.None:
                                    default:
                                        break;
                                }

                                MesParam.Instance.SaveParam();
                            }
                        }
                    }
                    #endregion

                    #region 零部件上机
                    if (InstallCodeDataList.Count > 0)
                    {
                        InstallCodeDataKit[] installCodeDatas;
                        lock (InstallCodeLock)
                        {
                            installCodeDatas = new InstallCodeDataKit[InstallCodeDataList.Count];
                            InstallCodeDataList.CopyTo(installCodeDatas);
                            InstallCodeDataList.Clear();
                        }

                        for (int i = 0; i < installCodeDatas.Length; i++)
                        {
                            switch (installCodeDatas[i].ScanType)
                            {
                                case EScanType.AnoTabCut:
                                    Invoke((EventHandler)delegate { tb_AnoTabCut.Text = installCodeDatas[i].InstallCode; });
                                    break;
                                case EScanType.AnoElecCut:
                                    Invoke((EventHandler)delegate { tb_AnoElecCut.Text = installCodeDatas[i].InstallCode; });
                                    break;
                                case EScanType.CatTabCut:
                                    Invoke((EventHandler)delegate { tb_CatTabCut.Text = installCodeDatas[i].InstallCode; });
                                    break;
                                case EScanType.CatElecCut:
                                    Invoke((EventHandler)delegate { tb_CatElecCut.Text = installCodeDatas[i].InstallCode; });
                                    break;
                                case EScanType.C_SepaCut:
                                    Invoke((EventHandler)delegate { tb_C_SepaCut.Text = installCodeDatas[i].InstallCode; });
                                    break;
                                case EScanType.D_SepaCut:
                                    Invoke((EventHandler)delegate { tb_D_SepaCut.Text = installCodeDatas[i].InstallCode; });
                                    break;
                                case EScanType.E_SepaCut:
                                    Invoke((EventHandler)delegate { tb_E_SepaCut.Text = installCodeDatas[i].InstallCode; });
                                    break;
                                case EScanType.CodeTapeCut:
                                    Invoke((EventHandler)delegate { tb_CodeTapeCut.Text = installCodeDatas[i].InstallCode; });
                                    break;
                                case EScanType.None:
                                default:
                                    break;
                            }

                            ComponentInstallDataKit componentInstallData = new ComponentInstallDataKit();
                            componentInstallData.eventType = "E";
                            componentInstallData.factoryNo = MesParam.Instance.FactoryNo;
                            componentInstallData.workShopSection = MesParam.Instance.WorkShopSection;
                            componentInstallData.lineName = MesParam.Instance.LineName;
                            componentInstallData.transId = MesClient.GetMesTransId();
                            componentInstallData.eventTime = installCodeDatas[i].Time.ToString("yyyy-MM-dd HH:mm:ss");
                            componentInstallData.eventUser = string.IsNullOrEmpty(MesParam.Instance.OperateName) ?
                                                             MesParam.Instance.MachineNo : MesParam.Instance.OperateName;
                            componentInstallData.machineNo = MesParam.Instance.MachineNo;

                            CompInstallMapDataKit compInstallMapData = new CompInstallMapDataKit();
                            compInstallMapData.location = "NA";
                            compInstallMapData.partsNo = installCodeDatas[i].InstallCode;
                            compInstallMapData.quantity = "1";

                            componentInstallData.partsNoList = new List<CompInstallMapDataKit>();
                            componentInstallData.partsNoList.Add(compInstallMapData);

                            bool installResult = true;
                            string maxQty = "1000000", alertQty = "900000", usedQty = "100";
                            if (MesParam.Instance.OnlineState)
                            {
                                CompInstallResponseDataKit mesResponse = MesClient.ComponentInstallation(componentInstallData);

                                if (mesResponse == null || mesResponse.resultCode != "0")
                                {
                                    if (MesParam.Instance.ProductionMode != 3)
                                        installResult = false;
                                }
                                else
                                {
                                    if (mesResponse.partsNoList.Count > 0 &&
                                        !string.IsNullOrEmpty(mesResponse.partsNoList[0].maxQty) &&
                                        !string.IsNullOrEmpty(mesResponse.partsNoList[0].alertQty) &&
                                        !string.IsNullOrEmpty(mesResponse.partsNoList[0].usedQty))
                                    {
                                        maxQty = mesResponse.partsNoList[0].maxQty;
                                        alertQty = mesResponse.partsNoList[0].alertQty;
                                        usedQty = mesResponse.partsNoList[0].usedQty;
                                    }
                                }
                            }

                            ComUnit_CompInstall comUnit_CompInstall = CompUnitArr.Where(x => x.ScanType == installCodeDatas[i].ScanType).FirstOrDefault();

                            if (comUnit_CompInstall != null)
                            {
                                ComEndPort_Signal.AddExecuteUnit((comUnit_CompInstall, installResult ? "1" : "2", new string[] { maxQty, alertQty, usedQty, installCodeDatas[i].InstallCode }));

                                if (installResult)
                                {
                                    if (MesParam.Instance.ToolingUsageDict.ContainsKey(installCodeDatas[i].ScanType))
                                    {
                                        if (!MesParam.Instance.ToolingUsageDict[installCodeDatas[i].ScanType])
                                        {
                                            MesParam.Instance.ToolingUsageDict[installCodeDatas[i].ScanType] = true;
                                            comUnit_CompInstall.toolingUsageTime = DateTime.Now;
                                        }
                                    }
                                }
                            }

                            if (installResult)
                            {
                                bool onlineFlag = MesParam.Instance.OnlineState;

                                switch (installCodeDatas[i].ScanType)
                                {
                                    case EScanType.AnoTabCut:
                                        Invoke((EventHandler)delegate { tb_AnoTabCutShow.Text = installCodeDatas[i].InstallCode; });
                                        MesParam.Instance.AnoTabCutCode = installCodeDatas[i].InstallCode;
                                        MesParam.Instance.AnoTabCutCodeOnlineFlag = onlineFlag;
                                        break;
                                    case EScanType.AnoElecCut:
                                        Invoke((EventHandler)delegate { tb_AnoElecCutShow.Text = installCodeDatas[i].InstallCode; });
                                        MesParam.Instance.AnoElecCutCode = installCodeDatas[i].InstallCode;
                                        MesParam.Instance.AnoElecCutCodeOnlineFlag = onlineFlag;
                                        break;
                                    case EScanType.CatTabCut:
                                        Invoke((EventHandler)delegate { tb_CatTabCutShow.Text = installCodeDatas[i].InstallCode; });
                                        MesParam.Instance.CatTabCutCode = installCodeDatas[i].InstallCode;
                                        MesParam.Instance.CatTabCutCodeOnlineFlag = onlineFlag;
                                        break;
                                    case EScanType.CatElecCut:
                                        Invoke((EventHandler)delegate { tb_CatElecCutShow.Text = installCodeDatas[i].InstallCode; });
                                        MesParam.Instance.CatElecCutCode = installCodeDatas[i].InstallCode;
                                        MesParam.Instance.CatElecCutCodeOnlineFlag = onlineFlag;
                                        break;
                                    case EScanType.C_SepaCut:
                                        Invoke((EventHandler)delegate { tb_C_SepaCutShow.Text = installCodeDatas[i].InstallCode; });
                                        MesParam.Instance.C_SepaCutCode = installCodeDatas[i].InstallCode;
                                        MesParam.Instance.C_SepaCutCodeOnlineFlag = onlineFlag;
                                        break;
                                    case EScanType.D_SepaCut:
                                        Invoke((EventHandler)delegate { tb_D_SepaCutShow.Text = installCodeDatas[i].InstallCode; });
                                        MesParam.Instance.D_SepaCutCode = installCodeDatas[i].InstallCode;
                                        MesParam.Instance.D_SepaCutCodeOnlineFlag = onlineFlag;
                                        break;
                                    case EScanType.E_SepaCut:
                                        Invoke((EventHandler)delegate { tb_E_SepaCutShow.Text = installCodeDatas[i].InstallCode; });
                                        MesParam.Instance.E_SepaCutCode = installCodeDatas[i].InstallCode;
                                        MesParam.Instance.E_SepaCutCodeOnlineFlag = onlineFlag;
                                        break;
                                    case EScanType.CodeTapeCut:
                                        Invoke((EventHandler)delegate { tb_CodeTapeCutShow.Text = installCodeDatas[i].InstallCode; });
                                        MesParam.Instance.CodeTapeCutCode = installCodeDatas[i].InstallCode;
                                        MesParam.Instance.CodeTapeCutCodeOnlineFlag = onlineFlag;
                                        break;
                                    case EScanType.None:
                                    default:
                                        break;
                                }

                                MesParam.Instance.SaveParam();
                            }
                        }
                    }
                    #endregion

                    #region 条码进站
                    if (InboundDataList.Count > 0)
                    {
                        (ComUnit_AcqSignal, string)[] inboundDataDatas;
                        lock (InboundDataLock)
                        {
                            inboundDataDatas = new (ComUnit_AcqSignal, string)[InboundDataList.Count];
                            InboundDataList.CopyTo(inboundDataDatas);
                            InboundDataList.Clear();
                        }

                        for (int i = 0; i < inboundDataDatas.Length; i++)
                        {
                            InboundCheckDataKit inboundCheckData = new InboundCheckDataKit();
                            inboundCheckData.eventType = "E";
                            inboundCheckData.factoryNo = MesParam.Instance.FactoryNo;
                            inboundCheckData.workShopSection = MesParam.Instance.WorkShopSection;
                            inboundCheckData.lineName = MesParam.Instance.LineName;
                            inboundCheckData.transId = MesClient.GetMesTransId();
                            inboundCheckData.eventTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                            inboundCheckData.eventUser = string.IsNullOrEmpty(MesParam.Instance.OperateName) ?
                                                         MesParam.Instance.MachineNo : MesParam.Instance.OperateName;
                            inboundCheckData.machineNo = MesParam.Instance.MachineNo;
                            inboundCheckData.cavity = "";
                            inboundCheckData.wipOrderNo = MesParam.Instance.WipOrderNo;
                            inboundCheckData.oprSequenceNo = MesParam.Instance.OprSequenceNo;
                            inboundCheckData.isFirstProcess = "1";
                            inboundCheckData.inSnType = "C1";
                            inboundCheckData.container = "";

                            inboundCheckData.serialnoList = new List<InboundSerialnoDataKit>();
                            InboundSerialnoDataKit inboundSerialnoData = new InboundSerialnoDataKit();
                            inboundSerialnoData.serialno = inboundDataDatas[i].Item2;
                            inboundCheckData.serialnoList.Add(inboundSerialnoData);

                            bool inboundResult = true;
                            if (MesParam.Instance.OnlineState)
                            {
                                InboundResponseDataKit mesResponse = MesClient.InboundCheckAndData(inboundCheckData);

                                if (mesResponse == null || mesResponse.resultCode != "0")
                                {
                                    if (MesParam.Instance.ProductionMode != 3)
                                        inboundResult = false;
                                }
                            }
                            else
                            {
                                if (MesParam.Instance.OfflineDataUploadFlag)
                                    inboundCheckData.SaveXml($"{MesParam.Instance.GetInboundOfflinePath()}{inboundSerialnoData.serialno}.xml");
                            }

                            ComEndPort_Signal.AddExecuteUnit((inboundDataDatas[i].Item1, inboundResult ? "1" : "2", new string[] { inboundDataDatas[i].Item2 }));
                        }
                    }
                    #endregion

                    #region 条码出站
                    if (OutboundDataList.Count > 0)
                    {
                        #region 过程参数采集
                        if (MachProcDataList.Count > 0)
                        {
                            MachProcSerialnoDataKit[] machProcCollDatas;
                            lock (MachProcCollLock)
                            {
                                machProcCollDatas = new MachProcSerialnoDataKit[MachProcDataList.Count];
                                MachProcDataList.CopyTo(machProcCollDatas);
                                MachProcDataList.Clear();
                            }

                            for (int i = 0; i < machProcCollDatas.Length; i++)
                            {
                                MachProcParCollDataKit machProcParCollData = new MachProcParCollDataKit();
                                machProcParCollData.eventType = "E";
                                machProcParCollData.factoryNo = MesParam.Instance.FactoryNo;
                                machProcParCollData.workShopSection = MesParam.Instance.WorkShopSection;
                                machProcParCollData.lineName = MesParam.Instance.LineName;
                                machProcParCollData.transId = MesClient.GetMesTransId();
                                machProcParCollData.eventTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                                machProcParCollData.eventUser = string.IsNullOrEmpty(MesParam.Instance.OperateName) ?
                                                                MesParam.Instance.MachineNo : MesParam.Instance.OperateName;
                                machProcParCollData.machineNo = MesParam.Instance.MachineNo;

                                machProcParCollData.oprSequenceNo = MesParam.Instance.OprSequenceNo;
                                machProcParCollData.serialnoList = new List<MachProcSerialnoDataKit>();

                                MachProcSerialnoDataKit machProcSerialnoData = new MachProcSerialnoDataKit();
                                machProcSerialnoData.serialno = machProcCollDatas[i].serialno;

                                machProcSerialnoData.paramnoList = new List<MachProcParCollMapDataKit>();
                                machProcSerialnoData.paramnoList.AddRange(machProcCollDatas[i].paramnoList);

                                machProcParCollData.serialnoList.Add(machProcSerialnoData);

                                if (MesParam.Instance.OnlineState)
                                {
                                    MesResponseDataKit mesResponse = MesClient.MachProcParamCollect(machProcParCollData);
                                }
                            }
                        }
                        #endregion

                        OutboundSerialnoDataKit[] outboundSerialnoDatas;
                        lock (OutboundDataLock)
                        {
                            outboundSerialnoDatas = new OutboundSerialnoDataKit[OutboundDataList.Count];
                            OutboundDataList.CopyTo(outboundSerialnoDatas);
                            OutboundDataList.Clear();
                        }

                        for (int i = 0; i < outboundSerialnoDatas.Length; i++)
                        {
                            OutboundCheckDataKit outboundCheckData = new OutboundCheckDataKit();
                            outboundCheckData.eventType = "E";
                            outboundCheckData.factoryNo = MesParam.Instance.FactoryNo;
                            outboundCheckData.workShopSection = MesParam.Instance.WorkShopSection;
                            outboundCheckData.lineName = MesParam.Instance.LineName;
                            outboundCheckData.transId = MesClient.GetMesTransId();
                            outboundCheckData.eventTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                            outboundCheckData.eventUser = string.IsNullOrEmpty(MesParam.Instance.OperateName) ?
                                                          MesParam.Instance.MachineNo : MesParam.Instance.OperateName;
                            outboundCheckData.machineNo = MesParam.Instance.MachineNo;

                            outboundCheckData.wipOrderNo = MesParam.Instance.WipOrderNo;
                            outboundCheckData.oprSequenceNo = MesParam.Instance.OprSequenceNo;
                            outboundCheckData.isFirstProcess = "1";
                            outboundCheckData.outSnType = "C1";
                            outboundCheckData.oprType = "";
                            outboundCheckData.container = "";

                            outboundCheckData.serialnoList = new List<OutboundSerialnoDataKit>();
                            outboundCheckData.serialnoList.Add(outboundSerialnoDatas[i]);

                            if (MesParam.Instance.OnlineState)
                            {
                                MesResponseDataKit mesResponse = MesClient.OutboundCheckAndData(outboundCheckData);

                                if (CodeReplaceUnit != null)
                                {
                                    if (MesParam.Instance.ProductionMode != 3)
                                    {
                                        if (mesResponse != null && outboundSerialnoDatas[i].reasonList == null)
                                            ComEndPort_Mes.AddExecuteUnit((CodeReplaceUnit, mesResponse.resultCode == "0" ? "1" : "2", null));
                                        else
                                        {
                                            ComEndPort_Mes.AddExecuteUnit((CodeReplaceUnit, "2", null));

                                            if (outboundSerialnoDatas[i].reasonList != null && outboundSerialnoDatas[i].reasonList.Count > 0)
                                            {
                                                string dataInfo = null;

                                                string reasonCode = outboundSerialnoDatas[i].reasonList[0].reasonCode;
                                                if (MesParam.Instance.BatteryNGTypeList.Any(x => x.NGCode == reasonCode))
                                                {
                                                    dataInfo = $"电芯出站NG：{MesParam.Instance.BatteryNGTypeList.Where(x => x.NGCode == reasonCode).ToArray()[0].NGInfo}";
                                                }

                                                if (!string.IsNullOrEmpty(dataInfo))
                                                {
                                                    TransferLogDataKit infoData = new TransferLogDataKit("客户端->PLC", dataInfo);
                                                    ALogHelper.ReceiveLogData(infoData);
                                                    Logger.Data.ReceiveTransferData(infoData);
                                                }
                                            }
                                        }
                                    }
                                    else
                                        ComEndPort_Mes.AddExecuteUnit((CodeReplaceUnit, "1", null));
                                }
                            }
                            else
                            {
                                if (CodeReplaceUnit != null)
                                    ComEndPort_Mes.AddExecuteUnit((CodeReplaceUnit, "1", null));

                                if (MesParam.Instance.OfflineDataUploadFlag)
                                    outboundCheckData.SaveXml($"{MesParam.Instance.GetOutboundOfflinePath()}{outboundSerialnoDatas[i].serialno}.xml");
                            }
                        }
                    }
                    #endregion

                    #region 离线数据上传
                    if (MesStateChangeFlag)
                    {
                        if (MesParam.Instance.OnlineState && MesParam.Instance.OfflineDataUploadFlag)
                        {
                            MesStateChangeFlag = false;

                            if (OfflineDataUploadThread == null || !OfflineDataUploadThread.IsAlive)
                            {
                                OfflineDataUploadThread = new Thread(OfflineDataUploadFunc);
                                OfflineDataUploadThread.IsBackground = true;
                                OfflineDataUploadThread.Start();
                            }
                        }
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

                    ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                              AlarmInfoDataKit.MSG_LEVEL_ERROR,
                                              ex.Message + ":" + source,
                                              "MES监控线程");
                }

                Thread.Sleep(50);
            }
        }

        private Thread OfflineDataUploadThread;
        public void OfflineDataUploadFunc()
        {
            try
            {
                string offlinePath = MesParam.Instance.GetOfflineDataPath();

                if (!Directory.Exists(offlinePath))
                    return;

                string[] directories = Directory.GetDirectories(offlinePath).OrderByDescending(x => x).ToArray();

                if (directories.Length > 0)
                {
                    InboundCheckDataKit inboundCheckData = new InboundCheckDataKit();
                    OutboundCheckDataKit outboundCheckData = new OutboundCheckDataKit();

                    for (int i = 0; i < directories.Length; i++)
                    {
                        string inboundDataPath = $"{directories[i]}\\条码进站\\";
                        if (Directory.Exists(inboundDataPath))
                        {
                            string[] filePaths = Directory.GetFiles(inboundDataPath);

                            for (int k = 0; k < filePaths.Length; k++)
                            {
                                inboundCheckData = inboundCheckData.LoadXml(filePaths[k]);

                                if (MesParam.Instance.OnlineState)
                                {
                                    MesClient.InboundCheckAndData(inboundCheckData);
                                    File.Delete(filePaths[k]);

                                    Thread.Sleep(500);
                                }
                                else
                                    return;
                            }

                            if (Directory.GetFiles(inboundDataPath).Length == 0)
                                Directory.Delete(inboundDataPath);
                        }

                        string outboundDataPath = $"{directories[i]}\\条码出站\\";
                        if (Directory.Exists(outboundDataPath))
                        {
                            string[] filePaths = Directory.GetFiles(outboundDataPath);

                            for (int k = 0; k < filePaths.Length; k++)
                            {
                                outboundCheckData = outboundCheckData.LoadXml(filePaths[k]);

                                if (MesParam.Instance.OnlineState)
                                {
                                    MesClient.OutboundCheckAndData(outboundCheckData);
                                    File.Delete(filePaths[k]);

                                    Thread.Sleep(500);
                                }
                                else
                                    return;
                            }

                            if (Directory.GetFiles(outboundDataPath).Length == 0)
                                Directory.Delete(outboundDataPath);
                        }

                        if (Directory.GetDirectories(directories[i]).Length == 0)
                            Directory.Delete(directories[i]);
                    }
                }
            }
            catch (Exception ex)
            {
                string source;
                int index = ex.StackTrace.IndexOf("\r");
                if (index != -1)
                    source = ex.StackTrace.Substring(0, index);
                else
                    source = ex.StackTrace;

                ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                          AlarmInfoDataKit.MSG_LEVEL_ERROR,
                                          ex.Message + ":" + source,
                                          "离线数据上传");
            }
        }

        private void tb_Code_TextChanged(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;

            string Code = textBox.Text;
            EScanType ScanType = EScanType.None;

            switch (textBox.Name)
            {
                case "tb_AnoCoil":
                    ScanType = EScanType.AnoCoil;
                    break;
                case "tb_AnoCoil2":
                    ScanType = EScanType.AnoCoil2;
                    break;
                case "tb_AnoOrder":
                    ScanType = EScanType.AnoOrder;
                    break;
                case "tb_CatCoil":
                    ScanType = EScanType.CatCoil;
                    break;
                case "tb_CatCoil2":
                    ScanType = EScanType.CatCoil2;
                    break;
                case "tb_CatOrder":
                    ScanType = EScanType.CatOrder;
                    break;
                case "tb_C_Sepa":
                    ScanType = EScanType.C_Sepa;
                    break;
                case "tb_D_Sepa":
                    ScanType = EScanType.D_Sepa;
                    break;
                case "tb_E_Sepa":
                    ScanType = EScanType.E_Sepa;
                    break;
                case "tb_C_Sepa2":
                    ScanType = EScanType.C_Sepa2;
                    break;
                case "tb_D_Sepa2":
                    ScanType = EScanType.D_Sepa2;
                    break;
                case "tb_E_Sepa2":
                    ScanType = EScanType.E_Sepa2;
                    break;
                case "tb_C_Tape":
                    ScanType = EScanType.C_Tape;
                    break;
                case "tb_C_Tape2":
                    ScanType = EScanType.C_Tape2;
                    break;
                case "tb_D_Tape":
                    ScanType = EScanType.D_Tape;
                    break;
                case "tb_D_Tape2":
                    ScanType = EScanType.D_Tape2;
                    break;
                case "tb_E_Tape":
                    ScanType = EScanType.E_Tape;
                    break;
                case "tb_E_Tape2":
                    ScanType = EScanType.E_Tape2;
                    break;
                case "tb_AnoTabCut":
                    ScanType = EScanType.AnoTabCut;
                    break;
                case "tb_AnoElecCut":
                    ScanType = EScanType.AnoElecCut;
                    break;
                case "tb_CatTabCut":
                    ScanType = EScanType.CatTabCut;
                    break;
                case "tb_CatElecCut":
                    ScanType = EScanType.CatElecCut;
                    break;
                case "tb_C_SepaCut":
                    ScanType = EScanType.C_SepaCut;
                    break;
                case "tb_D_SepaCut":
                    ScanType = EScanType.D_SepaCut;
                    break;
                case "tb_E_SepaCut":
                    ScanType = EScanType.E_SepaCut;
                    break;
                case "tb_CodeTapeCut":
                    ScanType = EScanType.CodeTapeCut;
                    break;
                default:
                    break;
            }

            bool uploadResult = true;
            if (ScanType < EScanType.None)
            {
                ComponentInstallDataKit componentInstallData = new ComponentInstallDataKit();
                componentInstallData.eventType = "E";
                componentInstallData.factoryNo = MesParam.Instance.FactoryNo;
                componentInstallData.workShopSection = MesParam.Instance.WorkShopSection;
                componentInstallData.lineName = MesParam.Instance.LineName;
                componentInstallData.transId = MesClient.GetMesTransId();
                componentInstallData.eventTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                componentInstallData.eventUser = string.IsNullOrEmpty(MesParam.Instance.OperateName) ?
                                                 MesParam.Instance.MachineNo : MesParam.Instance.OperateName;
                componentInstallData.machineNo = MesParam.Instance.MachineNo;

                CompInstallMapDataKit compInstallMapData = new CompInstallMapDataKit();
                compInstallMapData.location = "NA";
                compInstallMapData.partsNo = Code;
                compInstallMapData.quantity = "1";

                componentInstallData.partsNoList = new List<CompInstallMapDataKit>();
                componentInstallData.partsNoList.Add(compInstallMapData);

                CompInstallResponseDataKit mesResponse = MesClient.ComponentInstallation(componentInstallData);

                string maxQty = "1000000", alertQty = "900000", usedQty = "100";
                if (MesParam.Instance.OnlineState)
                {
                    if (mesResponse == null || mesResponse.resultCode != "0")
                    {
                        if (MesParam.Instance.ProductionMode != 3)
                            uploadResult = false;
                    }
                    else
                    {
                        if (mesResponse.partsNoList.Count > 0 &&
                            !string.IsNullOrEmpty(mesResponse.partsNoList[0].maxQty) &&
                            !string.IsNullOrEmpty(mesResponse.partsNoList[0].alertQty) &&
                            !string.IsNullOrEmpty(mesResponse.partsNoList[0].usedQty))
                        {
                            maxQty = mesResponse.partsNoList[0].maxQty;
                            alertQty = mesResponse.partsNoList[0].alertQty;
                            usedQty = mesResponse.partsNoList[0].usedQty;
                        }
                    }
                }

                ComUnit_CompInstall comUnit_CompInstall = CompUnitArr.Where(x => x.ScanType == ScanType).FirstOrDefault();

                if (comUnit_CompInstall != null)
                {
                    ComEndPort_Signal.AddExecuteUnit((comUnit_CompInstall, uploadResult ? "1" : "2", new string[] { maxQty, alertQty, usedQty, Code }));

                    if (uploadResult)
                    {
                        if (MesParam.Instance.ToolingUsageDict.ContainsKey(ScanType))
                        {
                            if (!MesParam.Instance.ToolingUsageDict[ScanType])
                            {
                                MesParam.Instance.ToolingUsageDict[ScanType] = true;
                                comUnit_CompInstall.toolingUsageTime = DateTime.Now;
                            }
                        }
                    }
                }
                else
                {
                    string dataInfo = $"未找到对应扫码单元！ 扫码类型:{Enum.GetName(typeof(EScanType), ScanType)}";
                    TransferLogDataKit infoData = new TransferLogDataKit("MES", dataInfo);
                    ALogHelper.ReceiveLogData(infoData);
                    Logger.Data.ReceiveTransferData(infoData);
                }
            }
            else
            {
                FeedingReportDataKit feedingReportData = new FeedingReportDataKit();
                feedingReportData.eventType = "E";
                feedingReportData.factoryNo = MesParam.Instance.FactoryNo;
                feedingReportData.workShopSection = MesParam.Instance.WorkShopSection;
                feedingReportData.lineName = MesParam.Instance.LineName;
                feedingReportData.transId = MesClient.GetMesTransId();
                feedingReportData.eventTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                feedingReportData.eventUser = string.IsNullOrEmpty(MesParam.Instance.OperateName) ?
                                              MesParam.Instance.MachineNo : MesParam.Instance.OperateName;
                feedingReportData.machineNo = MesParam.Instance.MachineNo;
                feedingReportData.labelno = Code;
                //feedingReportData.qty = "1";

                string quantity = "99999";
                if (MesParam.Instance.OnlineState && ScanType != EScanType.AnoOrder && ScanType != EScanType.CatOrder)
                {
                    FeedingResponseDataKit mesResponse = MesClient.FeedingReport(feedingReportData);

                    if (mesResponse == null || mesResponse.resultCode != "0")
                    {
                        if (MesParam.Instance.ProductionMode != 3)
                            uploadResult = false;
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(mesResponse.quantity))
                            quantity = (double.Parse(mesResponse.quantity) * 100).ToString("f0");
                    }
                }

                ComUnit_ScanSignal comUnit_Scan = ScanUnitArr.Where(x => x.ScanType == ScanType).FirstOrDefault();

                if (comUnit_Scan != null)
                    ComEndPort_Signal.AddExecuteUnit((comUnit_Scan, uploadResult ? "1" : "2", new string[] { Code, quantity }));
                else
                {
                    string dataInfo = $"未找到对应扫码单元！ 扫码类型:{Enum.GetName(typeof(EScanType), ScanType)}";
                    TransferLogDataKit infoData = new TransferLogDataKit("MES", dataInfo);
                    ALogHelper.ReceiveLogData(infoData);
                    Logger.Data.ReceiveTransferData(infoData);
                }
            }

            if (!string.IsNullOrEmpty(Code) && ScanType != EScanType.None)
            {
                if (uploadResult)
                {
                    bool onlineFlag = MesParam.Instance.OnlineState;

                    TransferScanLogDataKit scanLogDataKit = new TransferScanLogDataKit(Enum.GetName(typeof(EScanType), ScanType), Code);
                    Logger.Data.ReceiveTransferData(scanLogDataKit);

                    switch (ScanType)
                    {
                        case EScanType.AnoCoil:
                            tb_AnoCoilShow.Text = Code;
                            MesParam.Instance.AnoCoilCode = Code;
                            MesParam.Instance.AnoCoilCodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.AnoCoil2:
                            tb_AnoCoil2Show.Text = Code;
                            MesParam.Instance.AnoCoil2Code = Code;
                            MesParam.Instance.AnoCoil2CodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.AnoOrder:
                            tb_AnoOrderShow.Text = Code;
                            MesParam.Instance.AnoOrderCode = Code;
                            break;
                        case EScanType.CatCoil:
                            tb_CatCoilShow.Text = Code;
                            MesParam.Instance.CatCoilCode = Code;
                            MesParam.Instance.CatCoilCodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.CatCoil2:
                            tb_CatCoil2Show.Text = Code;
                            MesParam.Instance.CatCoil2Code = Code;
                            MesParam.Instance.CatCoil2CodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.CatOrder:
                            tb_CatOrderShow.Text = Code;
                            MesParam.Instance.CatOrderCode = Code;
                            break;
                        case EScanType.C_Sepa:
                            tb_C_SepaShow.Text = Code;
                            MesParam.Instance.C_SepaCode = Code;
                            MesParam.Instance.C_SepaCodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.D_Sepa:
                            tb_D_SepaShow.Text = Code;
                            MesParam.Instance.D_SepaCode = Code;
                            MesParam.Instance.D_SepaCodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.E_Sepa:
                            tb_E_SepaShow.Text = Code;
                            MesParam.Instance.E_SepaCode = Code;
                            MesParam.Instance.E_SepaCodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.C_Sepa2:
                            tb_C_Sepa2Show.Text = Code;
                            MesParam.Instance.C_Sepa2Code = Code;
                            MesParam.Instance.C_Sepa2CodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.D_Sepa2:
                            tb_D_Sepa2Show.Text = Code;
                            MesParam.Instance.D_Sepa2Code = Code;
                            MesParam.Instance.D_Sepa2CodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.E_Sepa2:
                            tb_E_Sepa2Show.Text = Code;
                            MesParam.Instance.E_Sepa2Code = Code;
                            MesParam.Instance.E_Sepa2CodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.C_Tape:
                            tb_C_TapeShow.Text = Code;
                            MesParam.Instance.C_TapeCode = Code;
                            MesParam.Instance.C_TapeCodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.C_Tape2:
                            tb_C_Tape2Show.Text = Code;
                            MesParam.Instance.C_Tape2Code = Code;
                            MesParam.Instance.C_Tape2CodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.D_Tape:
                            tb_D_TapeShow.Text = Code;
                            MesParam.Instance.D_TapeCode = Code;
                            MesParam.Instance.D_TapeCodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.D_Tape2:
                            tb_D_Tape2Show.Text = Code;
                            MesParam.Instance.D_Tape2Code = Code;
                            MesParam.Instance.D_Tape2CodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.E_Tape:
                            tb_E_TapeShow.Text = Code;
                            MesParam.Instance.E_TapeCode = Code;
                            MesParam.Instance.E_TapeCodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.E_Tape2:
                            tb_E_Tape2Show.Text = Code;
                            MesParam.Instance.E_Tape2Code = Code;
                            MesParam.Instance.E_Tape2CodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.AnoTabCut:
                            tb_AnoTabCutShow.Text = Code;
                            MesParam.Instance.AnoTabCutCode = Code;
                            MesParam.Instance.AnoTabCutCodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.AnoElecCut:
                            tb_AnoElecCutShow.Text = Code;
                            MesParam.Instance.AnoElecCutCode = Code;
                            MesParam.Instance.AnoElecCutCodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.CatTabCut:
                            tb_CatTabCutShow.Text = Code;
                            MesParam.Instance.CatTabCutCode = Code;
                            MesParam.Instance.CatTabCutCodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.CatElecCut:
                            tb_CatElecCutShow.Text = Code;
                            MesParam.Instance.CatElecCutCode = Code;
                            MesParam.Instance.CatElecCutCodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.C_SepaCut:
                            tb_C_SepaCutShow.Text = Code;
                            MesParam.Instance.C_SepaCutCode = Code;
                            MesParam.Instance.C_SepaCutCodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.D_SepaCut:
                            tb_D_SepaCutShow.Text = Code;
                            MesParam.Instance.D_SepaCutCode = Code;
                            MesParam.Instance.D_SepaCutCodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.E_SepaCut:
                            tb_E_SepaCutShow.Text = Code;
                            MesParam.Instance.E_SepaCutCode = Code;
                            MesParam.Instance.E_SepaCutCodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.CodeTapeCut:
                            tb_CodeTapeCutShow.Text = Code;
                            MesParam.Instance.CodeTapeCutCode = Code;
                            MesParam.Instance.CodeTapeCutCodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.None:
                        default:
                            break;
                    }

                    MesParam.Instance.SaveParam();
                }
            }
        }

        private void FeedingReport_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            string Code = "";
            EScanType ScanType = EScanType.None;
            switch (button.Name)
            {
                case "btn_AnoCoil":
                    Code = tb_AnoCoil.Text.Trim();
                    ScanType = EScanType.AnoCoil;
                    break;
                case "btn_AnoCoil2":
                    Code = tb_AnoCoil2.Text.Trim();
                    ScanType = EScanType.AnoCoil2;
                    break;
                case "btn_AnoOrder":
                    Code = tb_AnoOrder.Text.Trim();
                    ScanType = EScanType.AnoOrder;
                    break;
                case "btn_CatCoil":
                    Code = tb_CatCoil.Text.Trim();
                    ScanType = EScanType.CatCoil;
                    break;
                case "btn_CatCoil2":
                    Code = tb_CatCoil2.Text.Trim();
                    ScanType = EScanType.CatCoil2;
                    break;
                case "btn_CatOrder":
                    Code = tb_CatOrder.Text.Trim();
                    ScanType = EScanType.CatOrder;
                    break;
                case "btn_C_Sepa":
                    Code = tb_C_Sepa.Text.Trim();
                    ScanType = EScanType.C_Sepa;
                    break;
                case "btn_D_Sepa":
                    Code = tb_D_Sepa.Text.Trim();
                    ScanType = EScanType.D_Sepa;
                    break;
                case "btn_E_Sepa":
                    Code = tb_E_Sepa.Text.Trim();
                    ScanType = EScanType.E_Sepa;
                    break;
                case "btn_C_Sepa2":
                    Code = tb_C_Sepa2.Text.Trim();
                    ScanType = EScanType.C_Sepa2;
                    break;
                case "btn_D_Sepa2":
                    Code = tb_D_Sepa2.Text.Trim();
                    ScanType = EScanType.D_Sepa2;
                    break;
                case "btn_E_Sepa2":
                    Code = tb_E_Sepa2.Text.Trim();
                    ScanType = EScanType.E_Sepa2;
                    break;
                case "btn_C_Tape":
                    Code = tb_C_Tape.Text.Trim();
                    ScanType = EScanType.C_Tape;
                    break;
                case "btn_C_Tape2":
                    Code = tb_C_Tape2.Text.Trim();
                    ScanType = EScanType.C_Tape2;
                    break;
                case "btn_D_Tape":
                    Code = tb_D_Tape.Text.Trim();
                    ScanType = EScanType.D_Tape;
                    break;
                case "btn_D_Tape2":
                    Code = tb_D_Tape2.Text.Trim();
                    ScanType = EScanType.D_Tape2;
                    break;
                case "btn_E_Tape":
                    Code = tb_E_Tape.Text.Trim();
                    ScanType = EScanType.E_Tape;
                    break;
                case "btn_E_Tape2":
                    Code = tb_E_Tape2.Text.Trim();
                    ScanType = EScanType.E_Tape2;
                    break;
                default:
                    break;
            }

            if (string.IsNullOrEmpty(Code))
            {
                MessageBox.Show("校验失败：条码为空！");
                return;
            }

            char endChar = Code[Code.Length - 1];
            if (ScanType == EScanType.AnoOrder || ScanType == EScanType.CatOrder)
            {
                //判断正/负极工单号是否以字母结尾
                if (!char.IsLetter(endChar))
                {
                    MessageBox.Show("校验失败：格式有误，正/负极工单号是以字母结尾！");
                    return;
                }
            }
            else
            {
                //判断物料条码是否以数字结尾
                if (!char.IsDigit(endChar))
                {
                    MessageBox.Show("校验失败：格式有误，物料条码是以数字结尾！");
                    return;
                }
            }

            FeedingReportDataKit feedingReportData = new FeedingReportDataKit();
            feedingReportData.eventType = "E";
            feedingReportData.factoryNo = MesParam.Instance.FactoryNo;
            feedingReportData.workShopSection = MesParam.Instance.WorkShopSection;
            feedingReportData.lineName = MesParam.Instance.LineName;
            feedingReportData.transId = MesClient.GetMesTransId();
            feedingReportData.eventTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            feedingReportData.eventUser = string.IsNullOrEmpty(MesParam.Instance.OperateName) ?
                                          MesParam.Instance.MachineNo : MesParam.Instance.OperateName;
            feedingReportData.machineNo = MesParam.Instance.MachineNo;
            feedingReportData.labelno = Code;
            feedingReportData.qty = "";

            bool uploadResult = true;
            string quantity = "99999";
            if (MesParam.Instance.OnlineState && ScanType != EScanType.AnoOrder && ScanType != EScanType.CatOrder)
            {
                FeedingResponseDataKit mesResponse = MesClient.FeedingReport(feedingReportData);

                if (mesResponse == null || mesResponse.resultCode != "0")
                {
                    if (MesParam.Instance.ProductionMode != 3)
                        uploadResult = false;
                }
                else
                {
                    if (!string.IsNullOrEmpty(mesResponse.quantity))
                        quantity = (double.Parse(mesResponse.quantity) * 100).ToString("f0");
                }
            }

            if (!string.IsNullOrEmpty(Code) && ScanType != EScanType.None)
            {
                ComUnit_ScanSignal comUnit_Scan = ScanUnitArr.Where(x => x.ScanType == ScanType).FirstOrDefault();

                if (comUnit_Scan != null)
                    ComEndPort_Signal.AddExecuteUnit((comUnit_Scan, uploadResult ? "1" : "2", new string[] { Code, quantity }));
                else
                {
                    string dataInfo = $"未找到对应扫码单元！ 扫码类型:{Enum.GetName(typeof(EScanType), ScanType)}";
                    TransferLogDataKit infoData = new TransferLogDataKit("MES", dataInfo);
                    ALogHelper.ReceiveLogData(infoData);
                    Logger.Data.ReceiveTransferData(infoData);
                }

                if (uploadResult)
                {
                    bool onlineFlag = MesParam.Instance.OnlineState;

                    //TransferScanLogDataKit scanLogDataKit = new TransferScanLogDataKit(Enum.GetName(typeof(EScanType), ScanType), Code);
                    //Logger.Data.ReceiveTransferData(scanLogDataKit);

                    switch (ScanType)
                    {
                        case EScanType.AnoCoil:
                            tb_AnoCoilShow.Text = Code;
                            MesParam.Instance.AnoCoilCode = Code;
                            MesParam.Instance.AnoCoilCodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.AnoCoil2:
                            tb_AnoCoil2Show.Text = Code;
                            MesParam.Instance.AnoCoil2Code = Code;
                            MesParam.Instance.AnoCoil2CodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.AnoOrder:
                            tb_AnoOrderShow.Text = Code;
                            MesParam.Instance.AnoOrderCode = Code;
                            break;
                        case EScanType.CatCoil:
                            tb_CatCoilShow.Text = Code;
                            MesParam.Instance.CatCoilCode = Code;
                            MesParam.Instance.CatCoilCodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.CatCoil2:
                            tb_CatCoil2Show.Text = Code;
                            MesParam.Instance.CatCoil2Code = Code;
                            MesParam.Instance.CatCoil2CodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.CatOrder:
                            tb_CatOrderShow.Text = Code;
                            MesParam.Instance.CatOrderCode = Code;
                            break;
                        case EScanType.C_Sepa:
                            tb_C_SepaShow.Text = Code;
                            MesParam.Instance.C_SepaCode = Code;
                            MesParam.Instance.C_SepaCodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.D_Sepa:
                            tb_D_SepaShow.Text = Code;
                            MesParam.Instance.D_SepaCode = Code;
                            MesParam.Instance.D_SepaCodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.E_Sepa:
                            tb_E_SepaShow.Text = Code;
                            MesParam.Instance.E_SepaCode = Code;
                            MesParam.Instance.E_SepaCodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.C_Sepa2:
                            tb_C_Sepa2Show.Text = Code;
                            MesParam.Instance.C_Sepa2Code = Code;
                            MesParam.Instance.C_Sepa2CodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.D_Sepa2:
                            tb_D_Sepa2Show.Text = Code;
                            MesParam.Instance.D_Sepa2Code = Code;
                            MesParam.Instance.D_Sepa2CodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.E_Sepa2:
                            tb_E_Sepa2Show.Text = Code;
                            MesParam.Instance.E_Sepa2Code = Code;
                            MesParam.Instance.E_Sepa2CodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.C_Tape:
                            tb_C_TapeShow.Text = Code;
                            MesParam.Instance.C_TapeCode = Code;
                            MesParam.Instance.C_TapeCodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.C_Tape2:
                            tb_C_Tape2Show.Text = Code;
                            MesParam.Instance.C_Tape2Code = Code;
                            MesParam.Instance.C_Tape2CodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.D_Tape:
                            tb_D_TapeShow.Text = Code;
                            MesParam.Instance.D_TapeCode = Code;
                            MesParam.Instance.D_TapeCodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.D_Tape2:
                            tb_D_Tape2Show.Text = Code;
                            MesParam.Instance.D_Tape2Code = Code;
                            MesParam.Instance.D_Tape2CodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.E_Tape:
                            tb_E_TapeShow.Text = Code;
                            MesParam.Instance.E_TapeCode = Code;
                            MesParam.Instance.E_TapeCodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.E_Tape2:
                            tb_E_Tape2Show.Text = Code;
                            MesParam.Instance.E_Tape2Code = Code;
                            MesParam.Instance.E_Tape2CodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.None:
                        default:
                            break;
                    }

                    MesParam.Instance.SaveParam();
                }
            }
        }

        private void ComponentInstall_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            string Code = "";
            EScanType ScanType = EScanType.None;
            switch (button.Name)
            {
                case "btn_AnoTabCut":
                    Code = tb_AnoTabCut.Text.Trim();
                    ScanType = EScanType.AnoTabCut;
                    break;
                case "btn_AnoElecCut":
                    Code = tb_AnoElecCut.Text.Trim();
                    ScanType = EScanType.AnoElecCut;
                    break;
                case "btn_CatTabCut":
                    Code = tb_CatTabCut.Text.Trim();
                    ScanType = EScanType.CatTabCut;
                    break;
                case "btn_CatElecCut":
                    Code = tb_CatElecCut.Text.Trim();
                    ScanType = EScanType.CatElecCut;
                    break;
                case "btn_C_SepaCut":
                    Code = tb_C_SepaCut.Text.Trim();
                    ScanType = EScanType.C_SepaCut;
                    break;
                case "btn_D_SepaCut":
                    Code = tb_D_SepaCut.Text.Trim();
                    ScanType = EScanType.D_SepaCut;
                    break;
                case "btn_E_SepaCut":
                    Code = tb_E_SepaCut.Text.Trim();
                    ScanType = EScanType.E_SepaCut;
                    break;
                case "btn_CodeTapeCut":
                    Code = tb_CodeTapeCut.Text.Trim();
                    ScanType = EScanType.CodeTapeCut;
                    break;
                default:
                    break;
            }

            if (string.IsNullOrEmpty(Code))
            {
                MessageBox.Show("校验失败：条码为空！");
                return;
            }

            ComponentInstallDataKit componentInstallData = new ComponentInstallDataKit();
            componentInstallData.eventType = "E";
            componentInstallData.factoryNo = MesParam.Instance.FactoryNo;
            componentInstallData.workShopSection = MesParam.Instance.WorkShopSection;
            componentInstallData.lineName = MesParam.Instance.LineName;
            componentInstallData.transId = MesClient.GetMesTransId();
            componentInstallData.eventTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            componentInstallData.eventUser = string.IsNullOrEmpty(MesParam.Instance.OperateName) ?
                                             MesParam.Instance.MachineNo : MesParam.Instance.OperateName;
            componentInstallData.machineNo = MesParam.Instance.MachineNo;

            CompInstallMapDataKit compInstallMapData = new CompInstallMapDataKit();
            compInstallMapData.location = "NA";
            compInstallMapData.partsNo = Code;
            compInstallMapData.quantity = "1";

            componentInstallData.partsNoList = new List<CompInstallMapDataKit>();
            componentInstallData.partsNoList.Add(compInstallMapData);

            bool uploadResult = true;
            string maxQty = "1000000", alertQty = "900000", usedQty = "100";
            if (MesParam.Instance.OnlineState)
            {
                CompInstallResponseDataKit mesResponse = MesClient.ComponentInstallation(componentInstallData);

                if (mesResponse == null || mesResponse.resultCode != "0")
                {
                    if (MesParam.Instance.ProductionMode != 3)
                        uploadResult = false;
                }
                else
                {
                    if (mesResponse.partsNoList.Count > 0 &&
                        !string.IsNullOrEmpty(mesResponse.partsNoList[0].maxQty) &&
                        !string.IsNullOrEmpty(mesResponse.partsNoList[0].alertQty) &&
                        !string.IsNullOrEmpty(mesResponse.partsNoList[0].usedQty))
                    {
                        maxQty = mesResponse.partsNoList[0].maxQty;
                        alertQty = mesResponse.partsNoList[0].alertQty;
                        usedQty = mesResponse.partsNoList[0].usedQty;
                    }
                }
            }

            if (!string.IsNullOrEmpty(Code) && ScanType != EScanType.None)
            {
                ComUnit_CompInstall comUnit_CompInstall = CompUnitArr.Where(x => x.ScanType == ScanType).FirstOrDefault();

                if (comUnit_CompInstall != null)
                {
                    ComEndPort_Signal.AddExecuteUnit((comUnit_CompInstall, uploadResult ? "1" : "2", new string[] { maxQty, alertQty, usedQty }));

                    if (uploadResult)
                    {
                        if (MesParam.Instance.ToolingUsageDict.ContainsKey(ScanType))
                        {
                            if (!MesParam.Instance.ToolingUsageDict[ScanType])
                            {
                                MesParam.Instance.ToolingUsageDict[ScanType] = true;
                                comUnit_CompInstall.toolingUsageTime = DateTime.Now;
                            }
                        }
                    }
                }
                else
                {
                    string dataInfo = $"未找到对应扫码单元！ 扫码类型:{Enum.GetName(typeof(EScanType), ScanType)}";
                    TransferLogDataKit infoData = new TransferLogDataKit("MES", dataInfo);
                    ALogHelper.ReceiveLogData(infoData);
                    Logger.Data.ReceiveTransferData(infoData);
                }

                if (uploadResult)
                {
                    bool onlineFlag = MesParam.Instance.OnlineState;

                    switch (ScanType)
                    {
                        case EScanType.AnoTabCut:
                            tb_AnoTabCutShow.Text = Code;
                            MesParam.Instance.AnoTabCutCode = Code;
                            MesParam.Instance.AnoTabCutCodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.AnoElecCut:
                            tb_AnoElecCutShow.Text = Code;
                            MesParam.Instance.AnoElecCutCode = Code;
                            MesParam.Instance.AnoElecCutCodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.CatTabCut:
                            tb_CatTabCutShow.Text = Code;
                            MesParam.Instance.CatTabCutCode = Code;
                            MesParam.Instance.CatTabCutCodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.CatElecCut:
                            tb_CatElecCutShow.Text = Code;
                            MesParam.Instance.CatElecCutCode = Code;
                            MesParam.Instance.CatElecCutCodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.C_SepaCut:
                            tb_C_SepaCutShow.Text = Code;
                            MesParam.Instance.C_SepaCutCode = Code;
                            MesParam.Instance.C_SepaCutCodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.D_SepaCut:
                            tb_D_SepaCutShow.Text = Code;
                            MesParam.Instance.D_SepaCutCode = Code;
                            MesParam.Instance.D_SepaCutCodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.E_SepaCut:
                            tb_E_SepaCutShow.Text = Code;
                            MesParam.Instance.E_SepaCutCode = Code;
                            MesParam.Instance.E_SepaCutCodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.CodeTapeCut:
                            tb_CodeTapeCutShow.Text = Code;
                            MesParam.Instance.CodeTapeCutCode = Code;
                            MesParam.Instance.CodeTapeCutCodeOnlineFlag = onlineFlag;
                            break;
                        case EScanType.None:
                        default:
                            break;
                    }

                    MesParam.Instance.SaveParam();
                }
            }
        }

        private void btn_IAddrSet_Click(object sender, EventArgs e)
        {
            var collect = Application.OpenForms[nameof(IAddrSetForm)];
            if (collect != null)
            {
                if (collect.WindowState == FormWindowState.Minimized)
                    collect.WindowState = FormWindowState.Normal;

                if (!collect.Visible)
                    collect.Visible = true;

                return;
            }

            IAddrSetForm dlg = new IAddrSetForm();
            dlg.StartPosition = FormStartPosition.CenterScreen;
            dlg.Show();
        }

        private bool MesStateChangeFlag = true;
        private void pb_MesState_Click(object sender, EventArgs e)
        {
            MesParam.Instance.OnlineState = !MesParam.Instance.OnlineState;
            MesParam.Instance.SaveParam();

            MesStateChangeFlag = true;
            UpdateMesState();
        }

        private void rb_Mode_CheckedChanged(object sender, EventArgs e)
        {
            int productionMode = -1;
            if (rb_onLineMode.Checked)
                productionMode = 1;
            else if (rb_offLineMode.Checked)
                productionMode = 2;
            else if (rb_errorProofMode.Checked)
                productionMode = 3;

            if (productionMode != -1 && MesParam.Instance.ProductionMode != productionMode)
            {
                MesParam.Instance.ProductionMode = productionMode;
                MesParam.Instance.SaveParam();
            }
        }

        private void UpdateMesState()
        {
            try
            {
                if (MesClient == null)
                {
                    MesClient = new MesInterface();
                    MesClient.Connect();
                }

                if (MesMonitorThread == null || !MesMonitorThread.IsAlive)
                {
                    MesMonitorThread = new Thread(MesMonitorFunc);
                    MesMonitorThread.IsBackground = true;
                    MesMonitorThread.Start();
                }

                if (MesParam.Instance.OnlineState)
                {
                    lb_MesState.Text = "MES当前状态：开启";
                    pb_MesState.Image = Resources.kaiguan_kai;

                    if (MesParam.Instance.UploadNGPictrue)
                    {
                        if (UploadPictrueThread == null || !UploadPictrueThread.IsAlive)
                        {
                            UploadPictrueThread = new Thread(UploadPictrueFunc);
                            UploadPictrueThread.IsBackground = true;
                            UploadPictrueThread.Start();
                        }
                    }
                    else
                    {
                        if (UploadPictrueThread != null && UploadPictrueThread.IsAlive)
                            UploadPictrueThread.Abort();
                    }
                }
                else
                {
                    lb_MesState.Text = "MES当前状态：关闭";
                    pb_MesState.Image = Resources.kaiguan_guan;

                    if (UploadPictrueThread != null && UploadPictrueThread.IsAlive)
                        UploadPictrueThread.Abort();
                }
            }
            catch (Exception ex)
            {
                string source;
                int index = ex.StackTrace.IndexOf("\r");
                if (index != -1)
                    source = ex.StackTrace.Substring(0, index);
                else
                    source = ex.StackTrace;

                ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                          AlarmInfoDataKit.MSG_LEVEL_ERROR,
                                          ex.Message + ":" + source,
                                          source);
            }
        }

        private void UpdateMesParam()
        {
            tb_MesServerAddr.Text = MesParam.Instance.MesServerAddr;
            tb_factoryNo.Text = MesParam.Instance.FactoryNo;
            tb_machineNo.Text = MesParam.Instance.MachineNo;
            tb_lineName.Text = MesParam.Instance.LineName;
            cb_workShopSection.Text = MesParam.Instance.WorkShopSection;

            for (int i = 0; i < MesParam.Instance.WipOrderNoList.Count; i++)
                cb_wipOrderNo.Items.Add(MesParam.Instance.WipOrderNoList[i]);

            cb_wipOrderNo.Text = MesParam.Instance.WipOrderNo;
            tb_oprSequenceNo.Text = MesParam.Instance.OprSequenceNo;

            if (MesParam.Instance.ProductionMode == 1)
                rb_onLineMode.Checked = true;
            else if(MesParam.Instance.ProductionMode == 2)
                rb_offLineMode.Checked = true;
            else
                rb_errorProofMode.Checked = true;

            tb_userIdShow.Text = MesParam.Instance.OperateName;

            tb_AnoCoilShow.Text = MesParam.Instance.AnoCoilCode;
            tb_AnoCoil2Show.Text = MesParam.Instance.AnoCoil2Code;
            tb_AnoOrderShow.Text = MesParam.Instance.AnoOrderCode;
            tb_CatCoilShow.Text = MesParam.Instance.CatCoilCode;
            tb_CatCoil2Show.Text = MesParam.Instance.CatCoil2Code;
            tb_CatOrderShow.Text = MesParam.Instance.CatOrderCode;
            tb_C_SepaShow.Text = MesParam.Instance.C_SepaCode;
            tb_D_SepaShow.Text = MesParam.Instance.D_SepaCode;
            tb_E_SepaShow.Text = MesParam.Instance.E_SepaCode;
            tb_C_Sepa2Show.Text = MesParam.Instance.C_Sepa2Code;
            tb_D_Sepa2Show.Text = MesParam.Instance.D_Sepa2Code;
            tb_E_Sepa2Show.Text = MesParam.Instance.E_Sepa2Code;
            tb_C_TapeShow.Text = MesParam.Instance.C_TapeCode;
            tb_D_TapeShow.Text = MesParam.Instance.D_TapeCode;
            tb_E_TapeShow.Text = MesParam.Instance.E_TapeCode;
            tb_C_Tape2Show.Text = MesParam.Instance.C_Tape2Code;
            tb_D_Tape2Show.Text = MesParam.Instance.D_Tape2Code;
            tb_E_Tape2Show.Text = MesParam.Instance.E_Tape2Code;
            tb_AnoTabCutShow.Text = MesParam.Instance.AnoTabCutCode;
            tb_AnoElecCutShow.Text = MesParam.Instance.AnoElecCutCode;
            tb_CatTabCutShow.Text = MesParam.Instance.CatTabCutCode;
            tb_CatElecCutShow.Text = MesParam.Instance.CatElecCutCode;
            tb_C_SepaCutShow.Text = MesParam.Instance.C_SepaCutCode;
            tb_D_SepaCutShow.Text = MesParam.Instance.D_SepaCutCode;
            tb_E_SepaCutShow.Text = MesParam.Instance.E_SepaCutCode;
            tb_CodeTapeCutShow.Text = MesParam.Instance.CodeTapeCutCode;

            treeView_InsideIP.Nodes.Clear();
            for (int i = 0; i < MesParam.Instance.IntranetInfoDataList.Count; i++)
            {
                TreeNode node = new TreeNode();
                node.Text = MesParam.Instance.IntranetInfoDataList[i].NetIP + " " +
                            MesParam.Instance.IntranetInfoDataList[i].ComputerName;
                node.Tag = MesParam.Instance.IntranetInfoDataList[i].NetIP;

                treeView_InsideIP.Nodes.Add(node);
            }
        }

        private void btn_SaveEquipInfo_Click(object sender, EventArgs e)
        {
            MesParam.Instance.MesServerAddr = tb_MesServerAddr.Text.Trim();
            MesParam.Instance.FactoryNo = tb_factoryNo.Text.Trim();
            MesParam.Instance.LineName = tb_lineName.Text.Trim();
            MesParam.Instance.MachineNo = tb_machineNo.Text.Trim();
            MesParam.Instance.WorkShopSection = cb_workShopSection.Text.Trim();
            MesParam.Instance.WipOrderNo = cb_wipOrderNo.Text.Trim();
            MesParam.Instance.OprSequenceNo = tb_oprSequenceNo.Text.Trim();

            if (MesParam.Instance.SaveParam())
                MessageBox.Show("保存成功！", "提示");
            else
                MessageBox.Show("保存失败！", "提示");
        }

        private void btn_UserLogin_Click(object sender, EventArgs e)
        {
            string userID = tb_userId.Text.Trim();
            if (string.IsNullOrEmpty(userID))
            {
                MessageBox.Show("登录失败：员工账号为空！");
                return;
            }

            string userPassword = tb_userPassword.Text.Trim();
            if (string.IsNullOrEmpty(userPassword))
            {
                MessageBox.Show("登录失败：员工密码为空！");
                return;
            }

            UserLoginVerifyDataKit userLoginVerifyData = new UserLoginVerifyDataKit();
            userLoginVerifyData.eventType = "E";
            userLoginVerifyData.factoryNo = MesParam.Instance.FactoryNo;
            userLoginVerifyData.workShopSection = MesParam.Instance.WorkShopSection;
            userLoginVerifyData.lineName = MesParam.Instance.LineName;
            userLoginVerifyData.transId = MesClient.GetMesTransId();
            userLoginVerifyData.eventTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            userLoginVerifyData.eventUser = string.IsNullOrEmpty(MesParam.Instance.OperateName) ?
                                            MesParam.Instance.MachineNo : MesParam.Instance.OperateName;
            userLoginVerifyData.machineNo = MesParam.Instance.MachineNo;
            userLoginVerifyData.checkType = "P";
            userLoginVerifyData.userId = userID;
            userLoginVerifyData.password = userPassword;
            userLoginVerifyData.productionMode = MesParam.Instance.ProductionMode.ToString();

            LoginVerifyResponseDataKit mesResponse;
            if (MesParam.Instance.OnlineState)
                mesResponse = MesClient.UserLoginVerify(userLoginVerifyData);
            else
            {
                mesResponse = new LoginVerifyResponseDataKit();
                mesResponse.resultCode = "0";
                mesResponse.privilegeLevel = "E";
            }

            if (mesResponse != null && mesResponse.resultCode == "0")
            {
                tb_userIdShow.Text = userLoginVerifyData.userId;
                MesParam.Instance.OperateName = userLoginVerifyData.userId;
                MesParam.Instance.SaveParam();

                if (LimitUnitArr != null && LimitUnitArr.Length > 0)
                {
                    for (int i = 0; i < LimitUnitArr.Length; i++)
                        ComEndPort_Signal.AddExecuteUnit((LimitUnitArr[i], "1", new string[] { mesResponse.privilegeLevel, userLoginVerifyData.userId }));
                }
            }
            else if (MesParam.Instance.ProductionMode == 3)
            {
                tb_userIdShow.Text = userLoginVerifyData.userId;
                MesParam.Instance.OperateName = userLoginVerifyData.userId;
                MesParam.Instance.SaveParam();

                if (LimitUnitArr != null && LimitUnitArr.Length > 0)
                {
                    for (int i = 0; i < LimitUnitArr.Length; i++)
                        ComEndPort_Signal.AddExecuteUnit((LimitUnitArr[i], "1", new string[] { "E", userLoginVerifyData.userId }));
                }
            }
        }

        private void btn_UserLogout_Click(object sender, EventArgs e)
        {
            tb_userIdShow.Text = "";
            MesParam.Instance.OperateName = "";
            MesParam.Instance.SaveParam();

            if (LimitUnitArr != null && LimitUnitArr.Length > 0)
            {
                for (int i = 0; i < LimitUnitArr.Length; i++)
                    ComEndPort_Signal.AddExecuteUnit((LimitUnitArr[i], "1", new string[] { "", "" }));
            }
        }

        private ObtainProcessParDataKit ObtainProcessParData;
        private string ObtainProcessParPath = Application.StartupPath + "\\SysConfig\\MesParam\\ObtainProcessParData.ini";
        private void btn_ObtainParam_Click(object sender, EventArgs e)
        {
            ObtainProcessingInfoDataKit obtainProcessingInfoData = new ObtainProcessingInfoDataKit();
            obtainProcessingInfoData.eventType = "E";
            obtainProcessingInfoData.factoryNo = MesParam.Instance.FactoryNo;
            obtainProcessingInfoData.workShopSection = MesParam.Instance.WorkShopSection;
            obtainProcessingInfoData.lineName = MesParam.Instance.LineName;
            obtainProcessingInfoData.transId = MesClient.GetMesTransId();
            obtainProcessingInfoData.eventTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            obtainProcessingInfoData.eventUser = string.IsNullOrEmpty(MesParam.Instance.OperateName) ?
                                                 MesParam.Instance.MachineNo : MesParam.Instance.OperateName;
            obtainProcessingInfoData.machineNo = MesParam.Instance.MachineNo;

            ObtainProceInfoResponseDataKit mesResponse;
            if (MesParam.Instance.OnlineState)
                mesResponse = MesClient.ObtainProcessingInformation(obtainProcessingInfoData);
            else
            {
                mesResponse = new ObtainProceInfoResponseDataKit();
                mesResponse.resultCode = "1";
                mesResponse.resultMsg = "MES离线";
            }

            if (mesResponse != null && mesResponse.resultCode == "0")
            {
                var collect = Application.OpenForms[nameof(ObtainParamForm)];
                collect?.Close();

                ObtainParamForm dlg = new ObtainParamForm(mesResponse);
                dlg.StartPosition = FormStartPosition.CenterScreen;
                dlg.FormClosed += (sender1, e1) => { dlg = null; };

                dlg.SaveEvent += (sender1, e1) =>
                {
                    if (e1 is ObtainProceInfoResponseDataKit param)
                    {
                        MesParam.Instance.OprSequenceNo = param.currOprSequenceNo;
                        MesParam.Instance.WipOrderNoList = new List<string>();
                        for (int i = 0; i < param.wipOrderData.Count; i++)
                            MesParam.Instance.WipOrderNoList.Add(param.wipOrderData[i].wipOrderNo);

                        if (param.wipOrderData.Count > 0)
                            MesParam.Instance.WipOrderNo = param.wipOrderData[0].wipOrderNo;
                        else
                            MesParam.Instance.WipOrderNo = "";

                        MesParam.Instance.SaveParam();

                        Invoke((EventHandler)delegate
                        {
                            cb_wipOrderNo.Items.Clear();
                            for (int i = 0; i < MesParam.Instance.WipOrderNoList.Count; i++)
                                cb_wipOrderNo.Items.Add(MesParam.Instance.WipOrderNoList[i]);

                            cb_wipOrderNo.Text = MesParam.Instance.WipOrderNo;
                            tb_oprSequenceNo.Text = MesParam.Instance.OprSequenceNo;
                        });

                        List<ObtainProductParamDataKit> obtainProductParamDatas = new List<ObtainProductParamDataKit>();
                        obtainProductParamDatas.AddRange(param.equipmentParameter);
                        obtainProductParamDatas.AddRange(param.productParameter);

                        ObtainProcessParData = new ObtainProcessParDataKit();

                        for (int i = 0; i < obtainProductParamDatas.Count; i++)
                        {
                            double standardValue, upperValue, lowerValue;
                            if (string.IsNullOrEmpty(obtainProductParamDatas[i].parameterNo) ||
                                string.IsNullOrEmpty(obtainProductParamDatas[i].upperValue) ||
                                string.IsNullOrEmpty(obtainProductParamDatas[i].lowerValue) ||
                                !double.TryParse(obtainProductParamDatas[i].standardValue, out standardValue) ||
                                !double.TryParse(obtainProductParamDatas[i].upperValue.Replace("&", ""), out upperValue) ||
                                !double.TryParse(obtainProductParamDatas[i].lowerValue.Replace("&", ""), out lowerValue))
                            {
                                continue;
                            }

                            switch (obtainProductParamDatas[i].parameterNo)
                            {
                                case "C3050-001":
                                    ObtainProcessParData.AnoTier_Std = int.Parse(standardValue.ToString("f0"));
                                    ObtainProcessParData.AnoTier_Max = int.Parse(upperValue.ToString("f0"));
                                    ObtainProcessParData.AnoTier_Min = int.Parse(lowerValue.ToString("f0"));
                                    break;
                                case "C3050-002":
                                    ObtainProcessParData.CatTier_Std = int.Parse(standardValue.ToString("f0"));
                                    ObtainProcessParData.CatTier_Max = int.Parse(upperValue.ToString("f0"));
                                    ObtainProcessParData.CatTier_Min = int.Parse(lowerValue.ToString("f0"));
                                    break;
                                case "C3050-003":
                                    ObtainProcessParData.AnoToCatDist_Up_Std = standardValue;
                                    ObtainProcessParData.AnoToCatDist_Up_Max = upperValue;
                                    ObtainProcessParData.AnoToCatDist_Up_Min = lowerValue;
                                    break;
                                case "C3050-004":
                                    ObtainProcessParData.AnoToCatDist_Do_Std = standardValue;
                                    ObtainProcessParData.AnoToCatDist_Do_Max = upperValue;
                                    ObtainProcessParData.AnoToCatDist_Do_Min = lowerValue;
                                    break;
                                case "C3050-005":
                                    ObtainProcessParData.SepaToCatDist_Up_Std = standardValue;
                                    ObtainProcessParData.SepaToCatDist_Up_Max = upperValue;
                                    ObtainProcessParData.SepaToCatDist_Up_Min = lowerValue;
                                    break;
                                case "C3050-006":
                                    ObtainProcessParData.SepaToCatDist_Do_Std = standardValue;
                                    ObtainProcessParData.SepaToCatDist_Do_Max = upperValue;
                                    ObtainProcessParData.SepaToCatDist_Do_Min = lowerValue;
                                    break;
                                case "C3050-007":
                                    ObtainProcessParData.AnoToCatDist_Lt_Std = standardValue;
                                    ObtainProcessParData.AnoToCatDist_Lt_Max = upperValue;
                                    ObtainProcessParData.AnoToCatDist_Lt_Min = lowerValue;
                                    break;
                                case "C3050-008":
                                    ObtainProcessParData.AnoToCatDist_Rt_Std = standardValue;
                                    ObtainProcessParData.AnoToCatDist_Rt_Max = upperValue;
                                    ObtainProcessParData.AnoToCatDist_Rt_Min = lowerValue;
                                    break;
                                case "C3050-009":
                                    ObtainProcessParData.SepaToCatDist_Lt_Std = standardValue;
                                    ObtainProcessParData.SepaToCatDist_Lt_Max = upperValue;
                                    ObtainProcessParData.SepaToCatDist_Lt_Min = lowerValue;
                                    break;
                                case "C3050-010":
                                    ObtainProcessParData.SepaToCatDist_Rt_Std = standardValue;
                                    ObtainProcessParData.SepaToCatDist_Rt_Max = upperValue;
                                    ObtainProcessParData.SepaToCatDist_Rt_Min = lowerValue;
                                    break;
                                case "C3050-012":
                                    ObtainProcessParData.AnoCoilTension_Std = standardValue;
                                    ObtainProcessParData.AnoCoilTension_Max = upperValue;
                                    ObtainProcessParData.AnoCoilTension_Min = lowerValue;
                                    break;
                                case "C3050-013":
                                    ObtainProcessParData.AnoFeedLength_Std = standardValue;
                                    ObtainProcessParData.AnoFeedLength_Max = upperValue;
                                    ObtainProcessParData.AnoFeedLength_Min = lowerValue;
                                    break;
                                case "C3050-015":
                                    ObtainProcessParData.AnoTabCoatHeight_Std = standardValue;
                                    ObtainProcessParData.AnoTabCoatHeight_Max = upperValue;
                                    ObtainProcessParData.AnoTabCoatHeight_Min = lowerValue;
                                    break;
                                case "C3050-016":
                                    ObtainProcessParData.AnoElecWidth_Std = standardValue;
                                    ObtainProcessParData.AnoElecWidth_Max = upperValue;
                                    ObtainProcessParData.AnoElecWidth_Min = lowerValue;
                                    break;
                                case "C3050-017":
                                    ObtainProcessParData.AnoElecHeight_Std = standardValue;
                                    ObtainProcessParData.AnoElecHeight_Max = upperValue;
                                    ObtainProcessParData.AnoElecHeight_Min = lowerValue;
                                    break;
                                case "C3050-018":
                                    ObtainProcessParData.AnoTabWidth_Std = standardValue;
                                    ObtainProcessParData.AnoTabWidth_Max = upperValue;
                                    ObtainProcessParData.AnoTabWidth_Min = lowerValue;
                                    break;
                                case "C3050-019":
                                    ObtainProcessParData.AnoTabHeight_Std = standardValue;
                                    ObtainProcessParData.AnoTabHeight_Max = upperValue;
                                    ObtainProcessParData.AnoTabHeight_Min = lowerValue;
                                    break;
                                case "C3050-020":
                                    ObtainProcessParData.AnoLongShoulder_Std = standardValue;
                                    ObtainProcessParData.AnoLongShoulder_Max = upperValue;
                                    ObtainProcessParData.AnoLongShoulder_Min = lowerValue;
                                    break;
                                case "C3050-025":
                                    ObtainProcessParData.CatCoilTension_Std = standardValue;
                                    ObtainProcessParData.CatCoilTension_Max = upperValue;
                                    ObtainProcessParData.CatCoilTension_Min = lowerValue;
                                    break;
                                case "C3050-026":
                                    ObtainProcessParData.CatFeedLength_Std = standardValue;
                                    ObtainProcessParData.CatFeedLength_Max = upperValue;
                                    ObtainProcessParData.CatFeedLength_Min = lowerValue;
                                    break;
                                case "C3050-028":
                                    ObtainProcessParData.CatTabCoatHeight_Std = standardValue;
                                    ObtainProcessParData.CatTabCoatHeight_Max = upperValue;
                                    ObtainProcessParData.CatTabCoatHeight_Min = lowerValue;
                                    break;
                                case "C3050-029":
                                    ObtainProcessParData.CatElecWidth_Std = standardValue;
                                    ObtainProcessParData.CatElecWidth_Max = upperValue;
                                    ObtainProcessParData.CatElecWidth_Min = lowerValue;
                                    break;
                                case "C3050-030":
                                    ObtainProcessParData.CatElecHeight_Std = standardValue;
                                    ObtainProcessParData.CatElecHeight_Max = upperValue;
                                    ObtainProcessParData.CatElecHeight_Min = lowerValue;
                                    break;
                                case "C3050-031":
                                    ObtainProcessParData.CatTabWidth_Std = standardValue;
                                    ObtainProcessParData.CatTabWidth_Max = upperValue;
                                    ObtainProcessParData.CatTabWidth_Min = lowerValue;
                                    break;
                                case "C3050-032":
                                    ObtainProcessParData.CatTabHeight_Std = standardValue;
                                    ObtainProcessParData.CatTabHeight_Max = upperValue;
                                    ObtainProcessParData.CatTabHeight_Min = lowerValue;
                                    break;
                                case "C3050-033":
                                    ObtainProcessParData.CatLongShoulder_Std = standardValue;
                                    ObtainProcessParData.CatLongShoulder_Max = upperValue;
                                    ObtainProcessParData.CatLongShoulder_Min = lowerValue;
                                    break;
                                case "C3050-038":
                                    ObtainProcessParData.SepaTension_Std = standardValue;
                                    ObtainProcessParData.SepaTension_Max = upperValue;
                                    ObtainProcessParData.SepaTension_Min = lowerValue;
                                    break;
                                case "C3050-041":
                                    ObtainProcessParData.AnoToCat_LtUp_Up_Std = standardValue;
                                    ObtainProcessParData.AnoToCat_LtUp_Up_Max = upperValue;
                                    ObtainProcessParData.AnoToCat_LtUp_Up_Min = lowerValue;
                                    break;
                                case "C3050-042":
                                    ObtainProcessParData.AnoToCat_LtUp_Lt_Std = standardValue;
                                    ObtainProcessParData.AnoToCat_LtUp_Lt_Max = upperValue;
                                    ObtainProcessParData.AnoToCat_LtUp_Lt_Min = lowerValue;
                                    break;
                                case "C3050-043":
                                    ObtainProcessParData.AnoToCat_RtUp_Up_Std = standardValue;
                                    ObtainProcessParData.AnoToCat_RtUp_Up_Max = upperValue;
                                    ObtainProcessParData.AnoToCat_RtUp_Up_Min = lowerValue;
                                    break;
                                case "C3050-044":
                                    ObtainProcessParData.AnoToCat_RtUp_Rt_Std = standardValue;
                                    ObtainProcessParData.AnoToCat_RtUp_Rt_Max = upperValue;
                                    ObtainProcessParData.AnoToCat_RtUp_Rt_Min = lowerValue;
                                    break;
                                case "C3050-045":
                                    ObtainProcessParData.AnoToCat_LtDo_Do_Std = standardValue;
                                    ObtainProcessParData.AnoToCat_LtDo_Do_Max = upperValue;
                                    ObtainProcessParData.AnoToCat_LtDo_Do_Min = lowerValue;
                                    break;
                                case "C3050-046":
                                    ObtainProcessParData.AnoToCat_LtDo_Lt_Std = standardValue;
                                    ObtainProcessParData.AnoToCat_LtDo_Lt_Max = upperValue;
                                    ObtainProcessParData.AnoToCat_LtDo_Lt_Min = lowerValue;
                                    break;
                                case "C3050-047":
                                    ObtainProcessParData.AnoToCat_RtDo_Do_Std = standardValue;
                                    ObtainProcessParData.AnoToCat_RtDo_Do_Max = upperValue;
                                    ObtainProcessParData.AnoToCat_RtDo_Do_Min = lowerValue;
                                    break;
                                case "C3050-048":
                                    ObtainProcessParData.AnoToCat_RtDo_Rt_Std = standardValue;
                                    ObtainProcessParData.AnoToCat_RtDo_Rt_Max = upperValue;
                                    ObtainProcessParData.AnoToCat_RtDo_Rt_Min = lowerValue;
                                    break;
                                case "C3050-049":
                                    ObtainProcessParData.CatToSepa_LtUp_Up_Std = standardValue;
                                    ObtainProcessParData.CatToSepa_LtUp_Up_Max = upperValue;
                                    ObtainProcessParData.CatToSepa_LtUp_Up_Min = lowerValue;
                                    break;
                                case "C3050-050":
                                    ObtainProcessParData.CatToSepa_LtUp_Lt_Std = standardValue;
                                    ObtainProcessParData.CatToSepa_LtUp_Lt_Max = upperValue;
                                    ObtainProcessParData.CatToSepa_LtUp_Lt_Min = lowerValue;
                                    break;
                                case "C3050-051":
                                    ObtainProcessParData.CatToSepa_RtUp_Up_Std = standardValue;
                                    ObtainProcessParData.CatToSepa_RtUp_Up_Max = upperValue;
                                    ObtainProcessParData.CatToSepa_RtUp_Up_Min = lowerValue;
                                    break;
                                case "C3050-052":
                                    ObtainProcessParData.CatToSepa_RtUp_Rt_Std = standardValue;
                                    ObtainProcessParData.CatToSepa_RtUp_Rt_Max = upperValue;
                                    ObtainProcessParData.CatToSepa_RtUp_Rt_Min = lowerValue;
                                    break;
                                case "C3050-053":
                                    ObtainProcessParData.CatToSepa_LtDo_Do_Std = standardValue;
                                    ObtainProcessParData.CatToSepa_LtDo_Do_Max = upperValue;
                                    ObtainProcessParData.CatToSepa_LtDo_Do_Min = lowerValue;
                                    break;
                                case "C3050-054":
                                    ObtainProcessParData.CatToSepa_LtDo_Lt_Std = standardValue;
                                    ObtainProcessParData.CatToSepa_LtDo_Lt_Max = upperValue;
                                    ObtainProcessParData.CatToSepa_LtDo_Lt_Min = lowerValue;
                                    break;
                                case "C3050-055":
                                    ObtainProcessParData.CatToSepa_RtDo_Do_Std = standardValue;
                                    ObtainProcessParData.CatToSepa_RtDo_Do_Max = upperValue;
                                    ObtainProcessParData.CatToSepa_RtDo_Do_Min = lowerValue;
                                    break;
                                case "C3050-056":
                                    ObtainProcessParData.CatToSepa_RtDo_Rt_Std = standardValue;
                                    ObtainProcessParData.CatToSepa_RtDo_Rt_Max = upperValue;
                                    ObtainProcessParData.CatToSepa_RtDo_Rt_Min = lowerValue;
                                    break;
                                default:
                                    break;
                            }
                        }

                        ObtainProcessParData.DataReadFlag = true;
                        ObtainProcessParData.SaveIni(ObtainProcessParPath, "ObtainProcessParData");

                        if (PublicVar.Instance.Enable_ObtainParam)
                        {
                            if (ObtainUnitArr != null && ObtainUnitArr.Length > 0)
                                ComEndPort_Signal.AddExecuteUnit((ObtainUnitArr[0], "", ObtainProcessParData.GetProcessPar()));

                            Thread ObtainProcessParThread = new Thread(ObtainProcessParFunc);
                            ObtainProcessParThread.IsBackground = true;
                            ObtainProcessParThread.Start();
                        }

                        dlg.Close();
                    }
                };

                dlg.Show();
            }
            else
                MessageBox.Show($"获取工单及各参数失败！原因：{mesResponse.resultMsg}");
        }

        public void ObtainProcessParFunc()
        {
            try
            {
                string[] NetIPArray = MesParam.Instance.IntranetInfoDataList.Select(x => x.NetIP).ToArray();

                for (int i = 0; i < NetIPArray.Length; i++)
                {
                    string CurNetIP = NetIPArray[i];
                    string CurShareFolder = $"\\\\{NetIPArray[i]}\\{MesParam.Instance.ShareFolderName}";
                    string CurProcessParPath = $"\\\\{NetIPArray[i]}\\{MesParam.Instance.ShareFolderName}\\ObtainProcessParData.ini";

                    Ping ping = new Ping();
                    PingReply reply = ping.Send(CurNetIP);

                    if (reply.Status != IPStatus.Success || !TreeViewHelper.IsFolderShared(CurShareFolder))
                        continue;

                    File.Copy(ObtainProcessParPath, CurProcessParPath, true);
                }
            }
            catch (Exception ex)
            {
                string source;
                int index = ex.StackTrace.IndexOf("\r");
                if (index != -1)
                    source = ex.StackTrace.Substring(0, index);
                else
                    source = ex.StackTrace;

                ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                          AlarmInfoDataKit.MSG_LEVEL_ERROR,
                                          ex.Message + ":" + source,
                                          "MES参数下发线程");
            }
        }

        private void btn_ManualParam_Click(object sender, EventArgs e)
        {
            var collect = Application.OpenForms[nameof(ManualParamForm)];
            if (collect != null)
            {
                if (collect.WindowState == FormWindowState.Minimized)
                    collect.WindowState = FormWindowState.Normal;

                if (!collect.Visible)
                    collect.Visible = true;

                return;
            }

            ManualParamForm dlg = new ManualParamForm(ObtainProcessParData);
            dlg.StartPosition = FormStartPosition.CenterScreen;
            dlg.Show();
        }

        #region MES接口手动测试按钮
        private void btn_Unload_Click(object sender, EventArgs e)
        {
            UnloadReportDataKit unloadReportData = new UnloadReportDataKit();
            unloadReportData.eventType = "E";
            unloadReportData.factoryNo = MesParam.Instance.FactoryNo;
            unloadReportData.workShopSection = MesParam.Instance.WorkShopSection;
            unloadReportData.lineName = MesParam.Instance.LineName;
            unloadReportData.transId = MesClient.GetMesTransId();
            unloadReportData.eventTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            unloadReportData.eventUser = string.IsNullOrEmpty(MesParam.Instance.OperateName) ?
                                         MesParam.Instance.MachineNo : MesParam.Instance.OperateName;
            unloadReportData.machineNo = MesParam.Instance.MachineNo;
            unloadReportData.labelno = tb_RawCode.Text.Trim();
            unloadReportData.remainingQty = tb_RawQty.Text.Trim();
            if (int.Parse(unloadReportData.remainingQty) > 0)
                unloadReportData.isconsumption = "2";
            else
                unloadReportData.isconsumption = "1";

            MesResponseDataKit mesResponse = MesClient.UnloadReport(unloadReportData);
            if (mesResponse == null || mesResponse.resultCode != "0")
                MessageBox.Show("设备下料失败！");
            else
                MessageBox.Show("设备下料成功！");
        }

        private void btn_EquipState_Click(object sender, EventArgs e)
        {
            MachStatusReportDataKit machStatusReportData = new MachStatusReportDataKit();
            machStatusReportData.eventType = "E";
            machStatusReportData.factoryNo = MesParam.Instance.FactoryNo;
            machStatusReportData.workShopSection = MesParam.Instance.WorkShopSection;
            machStatusReportData.lineName = MesParam.Instance.LineName;
            machStatusReportData.transId = MesClient.GetMesTransId();
            machStatusReportData.eventTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            machStatusReportData.eventUser = string.IsNullOrEmpty(MesParam.Instance.OperateName) ?
                                             MesParam.Instance.MachineNo : MesParam.Instance.OperateName;
            machStatusReportData.machineNo = MesParam.Instance.MachineNo;
            machStatusReportData.status = tb_EquipState.Text.ToString();

            MesResponseDataKit mesResponse = MesClient.MachStatusReport(machStatusReportData);
            if (mesResponse == null || mesResponse.resultCode != "0")
                MessageBox.Show("设备状态上报失败！");
            else
                MessageBox.Show("设备状态上报成功！");
        }

        private void btn_Removal_Click(object sender, EventArgs e)
        {
            ComponentRemovalDataKit componentRemovalData = new ComponentRemovalDataKit();
            componentRemovalData.eventType = "E";
            componentRemovalData.factoryNo = MesParam.Instance.FactoryNo;
            componentRemovalData.workShopSection = MesParam.Instance.WorkShopSection;
            componentRemovalData.lineName = MesParam.Instance.LineName;
            componentRemovalData.transId = MesClient.GetMesTransId();
            componentRemovalData.eventTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            componentRemovalData.eventUser = string.IsNullOrEmpty(MesParam.Instance.OperateName) ?
                                             MesParam.Instance.MachineNo : MesParam.Instance.OperateName;
            componentRemovalData.machineNo = MesParam.Instance.MachineNo;

            CompRemovalMapDataKit compRemovalMapData = new CompRemovalMapDataKit();
            compRemovalMapData.location = "NA";
            compRemovalMapData.partsNo = tb_CompCode.Text.Trim();
            compRemovalMapData.status = tb_CompState.Text.Trim();

            componentRemovalData.partsNoList = new List<CompRemovalMapDataKit>();
            componentRemovalData.partsNoList.Add(compRemovalMapData);

            MesResponseDataKit mesResponse = MesClient.ComponentRemoval(componentRemovalData);
            if (mesResponse == null || mesResponse.resultCode != "0")
                MessageBox.Show("零部件下机失败！");
            else
                MessageBox.Show("零部件下机成功！");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ObtainProcessParData = new ObtainProcessParDataKit();

            #region MyRegion
            ObtainProcessParData.AnoTier_Std = 38;
            ObtainProcessParData.AnoTier_Max = 0;

            ObtainProcessParData.CatTier_Std = 39;
            ObtainProcessParData.CatTier_Max = 0;

            ObtainProcessParData.AnoToCatDist_Up_Std = 1;
            ObtainProcessParData.AnoToCatDist_Up_Max = 0.5;

            ObtainProcessParData.AnoToCatDist_Do_Std = 1;
            ObtainProcessParData.AnoToCatDist_Do_Max = 0.5;

            ObtainProcessParData.SepaToCatDist_Up_Std = 2.5;
            ObtainProcessParData.SepaToCatDist_Up_Max = 0.5;

            ObtainProcessParData.SepaToCatDist_Do_Std = 2.5;
            ObtainProcessParData.SepaToCatDist_Do_Max = 0.5;

            ObtainProcessParData.AnoToCatDist_Lt_Std = 1;
            ObtainProcessParData.AnoToCatDist_Lt_Max = 0.5;

            ObtainProcessParData.AnoToCatDist_Rt_Std = 1;
            ObtainProcessParData.AnoToCatDist_Rt_Max = 0.5;

            ObtainProcessParData.SepaToCatDist_Lt_Std = 1.5;
            ObtainProcessParData.SepaToCatDist_Lt_Max = 0.5;

            ObtainProcessParData.SepaToCatDist_Rt_Std = 1.5;
            ObtainProcessParData.SepaToCatDist_Rt_Max = 0.5;

            ObtainProcessParData.AnoCoilTension_Std = 300;
            ObtainProcessParData.AnoCoilTension_Max = 10;

            ObtainProcessParData.AnoFeedLength_Std = 141;
            ObtainProcessParData.AnoFeedLength_Max = 0.5;

            ObtainProcessParData.AnoTabCoatHeight_Std = 1.5;
            ObtainProcessParData.AnoTabCoatHeight_Max = 0.5;

            ObtainProcessParData.AnoElecWidth_Std = 141;
            ObtainProcessParData.AnoElecWidth_Max = 0.5;

            ObtainProcessParData.AnoElecHeight_Std = 98;
            ObtainProcessParData.AnoElecHeight_Max = 0.5;

            ObtainProcessParData.AnoTabWidth_Std = 44;
            ObtainProcessParData.AnoTabWidth_Max = 0.5;

            ObtainProcessParData.AnoTabHeight_Std = 23.5;
            ObtainProcessParData.AnoTabHeight_Max = 0.5;

            ObtainProcessParData.AnoLongShoulder_Std = 54.5;
            ObtainProcessParData.AnoLongShoulder_Max = 0.5;

            ObtainProcessParData.CatCoilTension_Std = 300;
            ObtainProcessParData.CatCoilTension_Max = 10;

            ObtainProcessParData.CatFeedLength_Std = 142;
            ObtainProcessParData.CatFeedLength_Max = 0.5;

            ObtainProcessParData.CatTabCoatHeight_Std = 1.5;
            ObtainProcessParData.CatTabCoatHeight_Max = 0.5;

            ObtainProcessParData.CatElecWidth_Std = 142;
            ObtainProcessParData.CatElecWidth_Max = 0.5;

            ObtainProcessParData.CatElecHeight_Std = 99;
            ObtainProcessParData.CatElecHeight_Max = 0.5;

            ObtainProcessParData.CatTabWidth_Std = 45;
            ObtainProcessParData.CatTabWidth_Max = 0.5;

            ObtainProcessParData.CatTabHeight_Std = 24;
            ObtainProcessParData.CatTabHeight_Max = 0.5;

            ObtainProcessParData.CatLongShoulder_Std = 56;
            ObtainProcessParData.CatLongShoulder_Max = 0.5;

            ObtainProcessParData.SepaTension_Std = 300;
            ObtainProcessParData.SepaTension_Max = 10;
            #endregion

            OrderInfoDataKit orderInfoData = new OrderInfoDataKit();
            orderInfoData.DeviceID = -99999;

            string jsonStr = IOExtension.ConvertJsonStr(ObtainProcessParData);
            orderInfoData.Data = jsonStr;

            SendOrderInfo(orderInfoData);
        }

        private void btn_Usage_Click(object sender, EventArgs e)
        {
            ToolingUsageDataKit toolingUsageData = new ToolingUsageDataKit();
            toolingUsageData.eventType = "E";
            toolingUsageData.factoryNo = MesParam.Instance.FactoryNo;
            toolingUsageData.workShopSection = MesParam.Instance.WorkShopSection;
            toolingUsageData.lineName = MesParam.Instance.LineName;
            toolingUsageData.transId = MesClient.GetMesTransId();
            toolingUsageData.eventTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            toolingUsageData.eventUser = string.IsNullOrEmpty(MesParam.Instance.OperateName) ?
                                         MesParam.Instance.MachineNo : MesParam.Instance.OperateName;
            toolingUsageData.machineNo = MesParam.Instance.MachineNo;

            ToolingUsageMapDataKit toolingUsageMapData = new ToolingUsageMapDataKit();
            toolingUsageMapData.partsNo = tb_CompCode.Text.Trim();
            toolingUsageMapData.useTimes = tb_CompQty.Text.Trim();

            toolingUsageData.partsNoList = new List<ToolingUsageMapDataKit>();
            toolingUsageData.partsNoList.Add(toolingUsageMapData);

            MesResponseDataKit mesResponse = MesClient.ToolingUsage(toolingUsageData);
            if (mesResponse == null || mesResponse.resultCode != "0")
                MessageBox.Show("零部件寿命上报失败！");
            else
                MessageBox.Show("零部件寿命上报成功！");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string columnName = "裸电芯条码";
                string columnName1 = "叠片工位";
                string columnName2 = "叠片层数";
                string columnName3 = "极片极性";
                string columnName4 = "单层对齐度结果";
                string columnName5 = "电芯对齐度结果";

                string Station = "";
                string batteryCode = "123";

                string tempPath = $"C:/Users/lenovo/Desktop/CY102_01#_E_20241113_05-11-42_RB2EB325066.csv";
                string filePath = $"{PublicVar.Instance.GetRootPath()}{PublicVar.Instance.DataDir}\\" +
                                  $"{DateTime.Now:yyyy-MM-dd}\\电芯数据\\{PublicVar.Instance.MachineNo}_" +
                                  $"{DateTime.Now:MMdd_HH-mm-ss}_123.csv";

                if (!File.Exists(tempPath))
                {
                    ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                              AlarmInfoDataKit.MSG_LEVEL_ALARM,
                                              $"未找到电芯编码",
                                              "电芯二维码替换");
                    return;
                }

                bool BatteryAlignResult = true;
                int ngLineCount = 0;
                List<string> validLines = new List<string>();
                List<string> ngLines = new List<string>();
                Dictionary<string, string> ngLineNum = new Dictionary<string, string>();

                string[] lines = File.ReadAllLines(tempPath, System.Text.Encoding.GetEncoding("gb2312"));

                #region 条码替换及电芯NG层数记录
                List<string> headers = lines[0].Split(',').ToList();
                int columnIndex = headers.IndexOf(columnName);
                int columnIndex1 = headers.IndexOf(columnName1);
                int columnIndex2 = headers.IndexOf(columnName2);
                int columnIndex3 = headers.IndexOf(columnName3);
                int columnIndex4 = headers.IndexOf(columnName4);
                int columnIndex5 = headers.IndexOf(columnName5);

                if (columnIndex == -1 || columnIndex1 == -1 || columnIndex2 == -1 || columnIndex3 == -1) return;

                if (columnIndex5 != -1) headers.RemoveAt(columnIndex5);
                if (columnIndex4 != -1) headers.RemoveAt(columnIndex4);

                validLines.Add(string.Join(",", headers));
                ngLines.Add(string.Join(",", headers));

                List<string> fields_last = new List<string>();
                List<string> fields = new List<string>();

                for (int i = 1; i < lines.Length; i++)
                {
                    fields = lines[i].Split(',').ToList();

                    if (i == 1 && fields.Count > columnIndex1)
                    {
                        Station = fields[columnIndex1];
                        filePath = $"{PublicVar.Instance.GetRootPath()}{PublicVar.Instance.DataDir}\\" +
                                   $"{DateTime.Now:yyyy-MM-dd}\\电芯数据\\{PublicVar.Instance.MachineNo}_" +
                                   $"{Station}_{DateTime.Now:yyyyMMdd_HH-mm-ss}_{batteryCode}.csv";
                    }

                    //将电芯编码替换成电芯二维码
                    if (fields.Count > columnIndex)
                        fields[columnIndex] = batteryCode;

                    bool curTierAlignResult = true;
                    bool batteryAlignResult = true;

                    if (columnIndex5 != -1 && fields.Count > columnIndex5)
                    {
                        batteryAlignResult = fields[columnIndex5] != "NG";
                        fields.RemoveAt(columnIndex5);
                    }

                    if (columnIndex4 != -1 && fields.Count > columnIndex4)
                    {
                        curTierAlignResult = fields[columnIndex4] != "NG";
                        fields.RemoveAt(columnIndex4);
                    }

                    //将单层对齐度NG的数据保存
                    if (!curTierAlignResult)
                    {
                        ngLineCount++;
                        BatteryAlignResult = false;

                        if (fields.Count > columnIndex2 && fields.Count > columnIndex3)
                        {
                            if (ngLineNum.ContainsKey(fields[columnIndex3]))
                                ngLineNum[fields[columnIndex3]] += $"，{fields[columnIndex2]}";
                            else
                                ngLineNum.Add(fields[columnIndex3], $"{fields[columnIndex2]}");
                        }

                        ngLines.Add(string.Join(",", fields));
                    }

                    //判断最后一层电芯对齐度结果是否与单层对齐度综合结果一致
                    if (i == lines.Length - 1 && columnIndex5 != -1)
                    {
                        if (batteryAlignResult != BatteryAlignResult)
                        {
                            ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                                      AlarmInfoDataKit.MSG_LEVEL_ALARM,
                                                      $"电芯对齐度结果与单层对齐度综合结果不一致！",
                                                      "电芯二维码替换");
                        }
                    }

                    if (i == 1)
                        fields_last = fields;
                    else
                    {
                        if (fields[columnIndex2] != fields_last[columnIndex2])
                            validLines.Add(string.Join(",", fields_last));

                        if (i == lines.Length - 1)
                            validLines.Add(string.Join(",", fields));
                        else
                            fields_last = fields;
                    }

                    //lines[i] = string.Join(",", fields);
                }

                lines = validLines.ToArray();
                #endregion

                int[] AnoOutboundDataIdx = null, CatOutboundDataIdx = null;
                int[] AnoMachProcDataIdx = null, CatMachProcDataIdx = null;
                int[] ProductConsumeIdx = null;

                List<OutboundProductParDataKit> OutboundParDataList = new List<OutboundProductParDataKit>();
                List<MachProcParCollMapDataKit> MachProcParDataList = new List<MachProcParCollMapDataKit>();
                List<string> ProductConsumeCode = new List<string>();

                for (int i = 1; i < lines.Length; i++)
                {
                    fields = lines[i].Split(',').ToList();
                    if (fields[columnIndex3] == "正极")
                    {
                        if (AnoOutboundDataIdx == null)
                        {
                            AnoOutboundDataIdx = new int[AnoOutboundDataDictKeys.Length];
                            for (int k = 0; k < AnoOutboundDataIdx.Length; k++)
                                AnoOutboundDataIdx[k] = headers.IndexOf(AnoOutboundDataDictKeys[k]);
                        }

                        for (int k = 0; k < AnoOutboundDataIdx.Length; k++)
                        {
                            if (AnoOutboundDataIdx[k] != -1 && fields.Count > AnoOutboundDataIdx[k])
                            {
                                OutboundProductParDataKit OutboundParData = new OutboundProductParDataKit();
                                OutboundParData.parameterCode = AnoOutboundDataDictVals[k];
                                OutboundParData.TextValue = fields[AnoOutboundDataIdx[k]];
                                OutboundParData.parameterResults = "0";
                                OutboundParData.seq = i.ToString();

                                OutboundParDataList.Add(OutboundParData);
                            }
                        }

                        if (i >= lines.Length - 2)
                        {
                            if (AnoMachProcDataIdx == null)
                            {
                                AnoMachProcDataIdx = new int[AnoMachProcDataDictKeys.Length];
                                for (int k = 0; k < AnoMachProcDataIdx.Length; k++)
                                    AnoMachProcDataIdx[k] = headers.IndexOf(AnoMachProcDataDictKeys[k]);
                            }

                            for (int k = 0; k < AnoMachProcDataIdx.Length; k++)
                            {
                                if (AnoMachProcDataIdx[k] != -1 && fields.Count > AnoMachProcDataIdx[k])
                                {
                                    MachProcParCollMapDataKit machProcParCollMapData = new MachProcParCollMapDataKit();
                                    machProcParCollMapData.paramno = AnoMachProcDataDictVals[k];
                                    machProcParCollMapData.paramValue = fields[AnoMachProcDataIdx[k]];
                                    machProcParCollMapData.parameterResults = "0";
                                    machProcParCollMapData.collectionTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                                    machProcParCollMapData.location = Station;

                                    MachProcParDataList.Add(machProcParCollMapData);
                                }
                            }
                        }
                    }
                    else
                    {
                        if (CatOutboundDataIdx == null)
                        {
                            CatOutboundDataIdx = new int[CatOutboundDataDictKeys.Length];
                            for (int k = 0; k < CatOutboundDataIdx.Length; k++)
                                CatOutboundDataIdx[k] = headers.IndexOf(CatOutboundDataDictKeys[k]);
                        }

                        for (int k = 0; k < CatOutboundDataIdx.Length; k++)
                        {
                            if (CatOutboundDataIdx[k] != -1 && fields.Count > CatOutboundDataIdx[k])
                            {
                                OutboundProductParDataKit OutboundParData = new OutboundProductParDataKit();
                                OutboundParData.parameterCode = CatOutboundDataDictVals[k];
                                OutboundParData.TextValue = fields[CatOutboundDataIdx[k]];
                                OutboundParData.parameterResults = "0";
                                OutboundParData.seq = i.ToString();

                                OutboundParDataList.Add(OutboundParData);
                            }
                        }

                        if (i >= lines.Length - 2)
                        {
                            if (CatMachProcDataIdx == null)
                            {
                                CatMachProcDataIdx = new int[CatMachProcDataDictKeys.Length];
                                for (int k = 0; k < CatMachProcDataIdx.Length; k++)
                                    CatMachProcDataIdx[k] = headers.IndexOf(CatMachProcDataDictKeys[k]);
                            }

                            for (int k = 0; k < CatMachProcDataIdx.Length; k++)
                            {
                                if (CatMachProcDataIdx[k] != -1 && fields.Count > CatMachProcDataIdx[k])
                                {
                                    MachProcParCollMapDataKit machProcParCollMapData = new MachProcParCollMapDataKit();
                                    machProcParCollMapData.paramno = CatMachProcDataDictVals[k];
                                    machProcParCollMapData.paramValue = fields[CatMachProcDataIdx[k]];
                                    machProcParCollMapData.parameterResults = "0";
                                    machProcParCollMapData.collectionTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                                    MachProcParDataList.Add(machProcParCollMapData);
                                }
                            }
                        }
                    }

                    if (ProductConsumeIdx == null)
                    {
                        ProductConsumeIdx = new int[ProductConsumeName.Length];
                        for (int k = 0; k < ProductConsumeIdx.Length; k++)
                            ProductConsumeIdx[k] = headers.IndexOf(ProductConsumeName[k]);
                    }

                    for (int k = 0; k < ProductConsumeIdx.Length; k++)
                    {
                        if (ProductConsumeIdx[k] != -1 && fields.Count > ProductConsumeIdx[k])
                        {
                            if (!ProductConsumeCode.Contains(fields[ProductConsumeIdx[k]]))
                                ProductConsumeCode.Add(fields[ProductConsumeIdx[k]]);
                        }
                    }
                }

                OutboundSerialnoDataKit outboundSerialnoData = new OutboundSerialnoDataKit();
                outboundSerialnoData.serialno = batteryCode;
                outboundSerialnoData.ProductionMode = MesParam.Instance.ProductionMode.ToString();
                outboundSerialnoData.inboundDate = "";
                outboundSerialnoData.outBoundDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                outboundSerialnoData.ProductConsume = new List<OutboundProductConsumeDataKit>();
                for (int i = 0; i < ProductConsumeCode.Count; i++)
                {
                    OutboundProductConsumeDataKit outboundProductConsumeData = new OutboundProductConsumeDataKit();
                    outboundProductConsumeData.labelNumber = ProductConsumeCode[i];
                    outboundProductConsumeData.qty = "";
                    outboundProductConsumeData.isConsumed = "";

                    outboundSerialnoData.ProductConsume.Add(outboundProductConsumeData);
                }

                outboundSerialnoData.productParam = new List<OutboundProductParDataKit>();
                outboundSerialnoData.productParam.AddRange(OutboundParDataList);

                FileInfo fileInfo = new FileInfo(filePath);
                if (!fileInfo.Directory.Exists)
                    fileInfo.Directory.Create();

                File.WriteAllLines(filePath, lines, System.Text.Encoding.GetEncoding("gb2312"));
            }
            catch (Exception ex)
            {
                string source;
                int index = ex.StackTrace.IndexOf("\r");
                if (index != -1)
                    source = ex.StackTrace.Substring(0, index);
                else
                    source = ex.StackTrace;

                ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                          AlarmInfoDataKit.MSG_LEVEL_ERROR,
                                          ex.Message + ":" + source,
                                          source);
            }
            finally
            {
                CodeReplacingFlag = false;
            }
        }

        private void btn_Outbound_Click(object sender, EventArgs e)
        {
            OutboundCheckDataKit outboundCheckData = new OutboundCheckDataKit();
            outboundCheckData.eventType = "E";
            outboundCheckData.factoryNo = MesParam.Instance.FactoryNo;
            outboundCheckData.workShopSection = MesParam.Instance.WorkShopSection;
            outboundCheckData.lineName = MesParam.Instance.LineName;
            outboundCheckData.transId = MesClient.GetMesTransId();
            outboundCheckData.eventTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            outboundCheckData.eventUser = string.IsNullOrEmpty(MesParam.Instance.OperateName) ?
                                         MesParam.Instance.MachineNo : MesParam.Instance.OperateName;
            outboundCheckData.machineNo = MesParam.Instance.MachineNo;

            outboundCheckData.wipOrderNo = MesParam.Instance.WipOrderNo;
            outboundCheckData.oprSequenceNo = MesParam.Instance.OprSequenceNo;
            outboundCheckData.isFirstProcess = "1";
            outboundCheckData.outSnType = "C1";
            outboundCheckData.oprType = "";
            outboundCheckData.container = "";

            outboundCheckData.serialnoList = new List<OutboundSerialnoDataKit>();

            OutboundSerialnoDataKit outboundSerialnoData = new OutboundSerialnoDataKit();
            outboundSerialnoData.serialno = tb_InboundCode.Text.Trim();
            outboundSerialnoData.ProductionMode = MesParam.Instance.ProductionMode.ToString();
            outboundSerialnoData.inboundDate = "";
            outboundSerialnoData.outBoundDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            outboundSerialnoData.traceabilityLevel = new List<OutboundLevelDataKit>();
            outboundSerialnoData.ProductConsume = new List<OutboundProductConsumeDataKit>();
            outboundSerialnoData.productParam = new List<OutboundProductParDataKit>();

            OutboundProductConsumeDataKit outboundProductConsumeData = new OutboundProductConsumeDataKit();
            outboundProductConsumeData.labelNumber = "RB2G4H02FJHKD01002";
            outboundProductConsumeData.qty = "1";
            outboundProductConsumeData.isConsumed = "0";

            outboundSerialnoData.ProductConsume.Add(outboundProductConsumeData);
            outboundCheckData.serialnoList.Add(outboundSerialnoData);

            MesResponseDataKit mesResponse = MesClient.OutboundCheckAndData(outboundCheckData);
            if (mesResponse == null || mesResponse.resultCode != "0")
                MessageBox.Show("条码出站失败！");
            else
                MessageBox.Show("条码出站成功！");
        }

        private void btn_ProcParamColl_Click(object sender, EventArgs e)
        {
            MachProcParCollDataKit machProcParCollData = new MachProcParCollDataKit();
            machProcParCollData.eventType = "E";
            machProcParCollData.factoryNo = MesParam.Instance.FactoryNo;
            machProcParCollData.workShopSection = MesParam.Instance.WorkShopSection;
            machProcParCollData.lineName = MesParam.Instance.LineName;
            machProcParCollData.transId = MesClient.GetMesTransId();
            machProcParCollData.eventTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            machProcParCollData.eventUser = string.IsNullOrEmpty(MesParam.Instance.OperateName) ?
                                         MesParam.Instance.MachineNo : MesParam.Instance.OperateName;
            machProcParCollData.machineNo = MesParam.Instance.MachineNo;

            machProcParCollData.oprSequenceNo = MesParam.Instance.OprSequenceNo;
            machProcParCollData.serialnoList = new List<MachProcSerialnoDataKit>();

            MachProcSerialnoDataKit machProcSerialnoData = new MachProcSerialnoDataKit();
            machProcSerialnoData.serialno = tb_InboundCode.Text.Trim();

            machProcSerialnoData.paramnoList = new List<MachProcParCollMapDataKit>();

            MachProcParCollMapDataKit machProcParCollMapData = new MachProcParCollMapDataKit();
            machProcParCollMapData.paramno = "C3050-011";
            machProcParCollMapData.paramValue = "OK";
            machProcParCollMapData.parameterResults = "0";
            machProcParCollMapData.seq = "1";
            machProcParCollMapData.collectionTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            machProcSerialnoData.paramnoList.Add(machProcParCollMapData);
            machProcParCollData.serialnoList.Add(machProcSerialnoData);

            MesResponseDataKit mesResponse = MesClient.MachProcParamCollect(machProcParCollData);
            if (mesResponse == null || mesResponse.resultCode != "0")
                MessageBox.Show("设备过程参数采集失败！");
            else
                MessageBox.Show("设备过程参数采集成功！");
        }

        private void btn_Inbound_Click(object sender, EventArgs e)
        {
            InboundCheckDataKit inboundCheckData = new InboundCheckDataKit();
            inboundCheckData.eventType = "E";
            inboundCheckData.factoryNo = MesParam.Instance.FactoryNo;
            inboundCheckData.workShopSection = MesParam.Instance.WorkShopSection;
            inboundCheckData.lineName = MesParam.Instance.LineName;
            inboundCheckData.transId = MesClient.GetMesTransId();
            inboundCheckData.eventTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            inboundCheckData.eventUser = string.IsNullOrEmpty(MesParam.Instance.OperateName) ?
                                         MesParam.Instance.MachineNo : MesParam.Instance.OperateName;
            inboundCheckData.machineNo = MesParam.Instance.MachineNo;
            inboundCheckData.cavity = "";
            inboundCheckData.wipOrderNo = MesParam.Instance.WipOrderNo;
            inboundCheckData.oprSequenceNo = MesParam.Instance.OprSequenceNo;
            inboundCheckData.isFirstProcess = "1";
            inboundCheckData.inSnType = "C1";
            inboundCheckData.container = "";

            inboundCheckData.serialnoList = new List<InboundSerialnoDataKit>();
            InboundSerialnoDataKit inboundSerialnoData = new InboundSerialnoDataKit();
            inboundSerialnoData.serialno = tb_InboundCode.Text.Trim();
            inboundCheckData.serialnoList.Add(inboundSerialnoData);

            InboundResponseDataKit mesResponse = MesClient.InboundCheckAndData(inboundCheckData);
            if (mesResponse == null || mesResponse.resultCode != "0")
                MessageBox.Show("条码进站失败！");
            else
                MessageBox.Show("条码进站成功！");
        }

        private void btn_AlarmUpload_Click(object sender, EventArgs e)
        {
            MachAlarmReportDataKit machAlarmReportData = new MachAlarmReportDataKit();
            machAlarmReportData.eventType = "E";
            machAlarmReportData.factoryNo = MesParam.Instance.FactoryNo;
            machAlarmReportData.workShopSection = MesParam.Instance.WorkShopSection;
            machAlarmReportData.lineName = MesParam.Instance.LineName;
            machAlarmReportData.transId = MesClient.GetMesTransId();
            machAlarmReportData.eventTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            machAlarmReportData.eventUser = string.IsNullOrEmpty(MesParam.Instance.OperateName) ?
                                            MesParam.Instance.MachineNo : MesParam.Instance.OperateName;
            machAlarmReportData.machineNo = MesParam.Instance.MachineNo;

            MachAlarmMapDataKit machAlarmMapData = new MachAlarmMapDataKit();
            machAlarmMapData.alarmCode = tb_AlarmCode.Text.Trim();
            machAlarmMapData.status = tb_AlarmType.Text.Trim();

            machAlarmReportData.alarmList = new List<MachAlarmMapDataKit>();
            machAlarmReportData.alarmList.Add(machAlarmMapData);

            MesResponseDataKit mesResponse = MesClient.MachAlarmReport(machAlarmReportData);
            if (mesResponse == null || mesResponse.resultCode != "0")
                MessageBox.Show("设备报警上传失败！");
            else
                MessageBox.Show("设备报警上传成功！");
        }
        #endregion 
        #endregion
    }
}
