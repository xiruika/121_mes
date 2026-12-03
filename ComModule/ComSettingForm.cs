using CustomControl;
using Enity;
using DataSet;
using Microsoft.Win32;
using PLC;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ComModule.Properties;
using System.Net.NetworkInformation;
using System.Threading;
using MesMoudle;
using MysqlMoudle;

namespace ComModule
{
    public partial class ComSettingForm : CustomForm
    {
        public Action MesParamChangeAction;
        public Action ComEndPortChangeAction;

        private List<EndPort> EndPorts;

        private List<string> portNames;
        private List<EthernetStruct> plcInfos;
        private List<List<ComUnit>> comUnits;

        private bool[] plcInfosChange;
        private bool[] comUnitsChange;

        private int endPortIndex = -1;

        private List<Panel> PanelList;

        public ComSettingForm()
        {
            InitializeComponent();
        }

        private void ComSettingForm_Load(object sender, EventArgs e)
        {
            this.TopMost = false;

            btn_Save.Enabled = false;

            PanelList = new List<Panel>
            {
                pl_Set,
                pl_Test,
                pl_Param,
                pl_MesPar,
                pl_Mysql
            };
        }

        private void ComSettingForm_Shown(object sender, EventArgs e)
        {
            btn_Set.PerformClick();
        }

        private Control curCtrl;
        private Color curBackColor;
        private Color curForeColor;

        private void MoveSidePanel(Control control)
        {
            if (control == null || control == curCtrl)
                return;

            if (curCtrl != null)
            {
                curCtrl.BackColor = curBackColor;
                curCtrl.ForeColor = curForeColor;
            }

            curCtrl = control;
            curBackColor = control.BackColor;
            curForeColor = control.ForeColor;

            curCtrl.BackColor = Color.White;
            curCtrl.ForeColor = Color.Black;

            pl_Side.Width = control.Width;
            pl_Side.Left = control.Left;
        }

        private ComControl.ComToolControl ComTool;
        private void Button_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            MoveSidePanel(btn);

            EthernetStruct info = new EthernetStruct();

            if (btn == btn_Set)
            {
                for (int i = 0; i < PanelList.Count; i++)
                {
                    if (PanelList[i] == pl_Set)
                    {
                        if (!PanelList[i].Visible)
                            PanelList[i].Visible = true;
                    }
                    else
                    {
                        if (PanelList[i].Visible)
                            PanelList[i].Visible = false;
                    }
                }

                SetPropertyReadOnly(info, nameof(info.PlcType), true);

                if (cb_ComPort.Items.Count == 0)
                {
                    if (portNames != null)
                    {
                        cb_ComPort.Items.Clear();
                        foreach (var item in portNames)
                        {
                            cb_ComPort.Items.Add(item);
                        }

                        if (cb_ComPort.Items.Count > 0)
                            cb_ComPort.SelectedIndex = 0;
                    }
                }
            }
            else if (btn == btn_Test)
            {
                for (int i = 0; i < PanelList.Count; i++)
                {
                    if (PanelList[i] == pl_Test)
                    {
                        if (!PanelList[i].Visible)
                            PanelList[i].Visible = true;
                    }
                    else
                    {
                        if (PanelList[i].Visible)
                            PanelList[i].Visible = false;
                    }
                }

                SetPropertyReadOnly(info, nameof(info.PlcType), false);

                if (ComTool == null)
                {
                    ComTool = new ComControl.ComToolControl();
                    ComTool.SetIniPath(PublicVar.Instance.GetConfigPath() + "PLC\\PLCCom.ini");

                    ComTool.Parent = pl_Test;
                    ComTool.Dock = DockStyle.Fill;
                }
                else
                    ComTool.RefershControl();
            }
            else if (btn == btn_Param)
            {
                for (int i = 0; i < PanelList.Count; i++)
                {
                    if (PanelList[i] == pl_Param)
                    {
                        if (!PanelList[i].Visible)
                            PanelList[i].Visible = true;
                    }
                    else
                    {
                        if (PanelList[i].Visible)
                            PanelList[i].Visible = false;
                    }
                }

                UpdateSysParam();
            }
            else if (btn == btn_MesPar)
            {
                for (int i = 0; i < PanelList.Count; i++)
                {
                    if (PanelList[i] == pl_MesPar)
                    {
                        if (!PanelList[i].Visible)
                            PanelList[i].Visible = true;
                    }
                    else
                    {
                        if (PanelList[i].Visible)
                            PanelList[i].Visible = false;
                    }
                }

                UpdateMesParam();
            }
            else if (btn == btn_Mysql)
            {
                for (int i = 0; i < PanelList.Count; i++)
                {
                    if (PanelList[i] == pl_Mysql)
                    {
                        if (!PanelList[i].Visible)
                            PanelList[i].Visible = true;
                    }
                    else
                    {
                        if (PanelList[i].Visible)
                            PanelList[i].Visible = false;
                    }
                }

                UpdateMysqlParam();
            }
        }

        #region 通讯端口设置
        public void SetComEndPort(List<EndPort> list)
        {
            try
            {
                if (list != null && list.Count > 0)
                {
                    portNames = new List<string>();
                    plcInfos = new List<EthernetStruct>();
                    comUnits = new List<List<ComUnit>>();

                    using (MemoryStream ms = new MemoryStream())
                    {
                        BinaryFormatter bf = new BinaryFormatter();
                        foreach (EndPort endPort in list)
                        {
                            ms.SetLength(0);
                            bf.Serialize(ms, endPort.PLCInfo);
                            ms.Position = 0;
                            EthernetStruct plcInfo = (EthernetStruct)bf.Deserialize(ms);
                            plcInfos.Add(plcInfo);

                            ms.SetLength(0);
                            bf.Serialize(ms, endPort.ComUnits);
                            ms.Position = 0;
                            List<ComUnit> comUnit = (List<ComUnit>)bf.Deserialize(ms);
                            comUnits.Add(comUnit);

                            portNames.Add(endPort.CurName);
                        }
                    }

                    plcInfosChange = new bool[plcInfos.Count];
                    comUnitsChange = new bool[comUnits.Count];
                }

                EndPorts = list;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "提示");
            }
        }

        private void cb_ComPort_SelectedIndexChanged(object sender, EventArgs e)
        {
            endPortIndex = cb_ComPort.SelectedIndex;
            if (endPortIndex == -1) return;

            if (plcInfos.Count <= endPortIndex || comUnits.Count <= endPortIndex)
                return;

            try
            {
                //PLCInfo参数显示
                EthernetStruct info = plcInfos[endPortIndex];
                pg_PlcInfo.SelectedObject = info;

                //通讯执行单元列表显示
                List<ComUnit> unitList = comUnits[endPortIndex];
                treeView_SelectFunc.Nodes.Clear();
                for (int i = 0; i < unitList.Count; i++)
                {
                    TreeNode node = new TreeNode();
                    node.Text = unitList[i].CurName;
                    node.Tag = unitList[i];

                    treeView_SelectFunc.Nodes.Add(node);
                }

                if (treeView_SelectFunc.Nodes.Count > 0)
                    treeView_SelectFunc.SelectedNode = treeView_SelectFunc.Nodes[0];
                else
                    pg_AddrInfo.SelectedObject = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "提示");
            }
        }

        private void pg_PlcInfo_PropertyValueChanged(object s, PropertyValueChangedEventArgs e)
        {
            try
            {
                if (e.ChangedItem.Value.ToString() != e.OldValue.ToString())
                {
                    if (plcInfosChange.Length > endPortIndex)
                    {
                        plcInfosChange[endPortIndex] = true;
                        btn_Save.Enabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "提示");
            }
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

        private void pg_AddrInfo_PropertyValueChanged(object s, PropertyValueChangedEventArgs e)
        {
            try
            {
                Type type = e.ChangedItem.GetType();
                PropertyInfo propertyInfo = type.GetProperty("PropertyName");
                string propertyName = (string)propertyInfo.GetValue(e.ChangedItem);

                PropertyGrid propertyGrid = s as PropertyGrid;
                ComUnit comUnit = propertyGrid?.SelectedObject as ComUnit;
                AddrInfo addrInfo = new AddrInfo();

                switch (propertyName)
                {
                    case nameof(comUnit.CurName):
                        {
                            if (comUnit.CurName != (string)e.OldValue)
                            {
                                for (int i = 0; i < treeView_SelectFunc.Nodes.Count; i++)
                                {
                                    if (treeView_SelectFunc.Nodes[i].Tag == comUnit)
                                    {
                                        treeView_SelectFunc.Nodes[i].Text = comUnit.CurName;
                                        break;
                                    }
                                }
                            }
                        }
                        break;
                    case nameof(addrInfo.AddrLabel):
                        {
                            if ((string)e.ChangedItem.Value != (string)e.OldValue)
                            {
                                propertyGrid.Refresh();
                            }
                        }
                        break;
                    default:
                        break;
                }

                bool flag = false;
                Type varType = Type.GetType(e.OldValue?.ToString());
                if (varType?.BaseType == typeof(AddrInfo))
                {
                    flag = true;
                }

                if (e.ChangedItem.Value?.ToString() != e.OldValue?.ToString() || flag)
                {
                    if (comUnitsChange.Length > endPortIndex)
                    {
                        comUnitsChange[endPortIndex] = true;
                        btn_Save.Enabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "提示");
            }
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            if (EndPorts == null) return;

            try
            {
                if (endPortIndex == -1 && !cb_SynSaveCom.Checked)
                {
                    MessageBox.Show("未选择需要保存的通讯端口！", "提示");
                    return;
                }

                int startIndex = endPortIndex;
                int endIndex = endPortIndex + 1;

                if (cb_SynSaveCom.Checked)
                {
                    startIndex = 0;
                    endIndex = EndPorts.Count;
                }

                List<EScanType> ScanTypeList;
                for (int k = startIndex; k < endIndex; k++)
                {
                    ScanTypeList = new List<EScanType>();

                    for (int i = 0; i < EndPorts[k].ComUnits.Count; i++)
                    {
                        if (EndPorts[k].ComUnits[i] is ComUnit_ScanSignal comUnit)
                        {
                            if (ScanTypeList.Contains(comUnit.ScanType))
                            {
                                MessageBox.Show($"{EndPorts[k].CurName}:扫码类型不具有唯一性，请确认唯一性后在保存！", "提示");
                                return;
                            }
                            else
                                ScanTypeList.Add(comUnit.ScanType);
                        }
                    }
                }

                bool ret = true;
                bool flag = false;
                string error = "";

                this.Cursor = Cursors.WaitCursor;

                using (MemoryStream ms = new MemoryStream())
                {
                    BinaryFormatter bf = new BinaryFormatter();
                    for (int i = startIndex; i < endIndex; i++)
                    {
                        if (plcInfosChange[i])
                        {
                            //克隆数据
                            ms.SetLength(0);
                            bf.Serialize(ms, plcInfos[i]);
                            ms.Position = 0;
                            EthernetStruct plcInfo = (EthernetStruct)bf.Deserialize(ms);

                            //关闭端口并更新通讯参数
                            flag = EndPorts[i].Close();
                            EndPorts[i].PLCInfo = plcInfo;

                            ret = ret && flag;
                            if (!flag)
                                error += $"{EndPorts[i].CurName}：关闭端口失败！\r\n";
                        }

                        if (comUnitsChange[i])
                        {
                            //克隆数据
                            ms.SetLength(0);
                            bf.Serialize(ms, comUnits[i]);
                            ms.Position = 0;
                            List<ComUnit> comUnit = (List<ComUnit>)bf.Deserialize(ms);

                            //更新通讯执行模块
                            flag = EndPorts[i].RegisterComUnit(false, true, comUnit.ToArray());

                            ret = ret && flag;
                            if (!flag)
                                error += $"{EndPorts[i].CurName}：注册模块失败！\r\n";
                        }

                        if (plcInfosChange[i])
                        {
                            //连接端口
                            flag = EndPorts[i].Connect();

                            ret = ret && flag;
                            if (!flag)
                                error += $"{EndPorts[i].CurName}：重新连接失败！\r\n";
                        }

                        if (plcInfosChange[i] || comUnitsChange[i])
                        {
                            //保存参数并复位
                            plcInfosChange[i] = false;
                            comUnitsChange[i] = false;

                            flag = EndPorts[i].Save();

                            ret = ret && flag;
                            if (!flag)
                                error += $"{EndPorts[i].CurName}：参数保存失败！\r\n";
                        }
                    }
                }

                this.Cursor = Cursors.Default;

                if (ret)
                {
                    bool enable = plcInfosChange.Any(x => x) || comUnitsChange.Any(x => x);
                    btn_Save.Enabled = enable;

                    ComEndPortChangeAction?.BeginInvoke(null, null);

                    MessageBox.Show("参数应用及保存成功！", "提示");
                }
                else
                {
                    MessageBox.Show("参数应用及保存失败！\r\n" + error, "提示");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "提示");
            }
        }

        private void SetPropertyVisibility(object obj, string propertyName, bool visible)
        {
            try
            {
                Type type = typeof(BrowsableAttribute);
                PropertyDescriptorCollection props = TypeDescriptor.GetProperties(obj);
                AttributeCollection attrs = props[propertyName].Attributes;
                FieldInfo fld = type.GetField("browsable", BindingFlags.Instance | BindingFlags.NonPublic);
                fld.SetValue(attrs[type], visible);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "提示");
            }
        }

        private void SetPropertyReadOnly(object obj, string propertyName, bool isReadOnly)
        {
            try
            {
                Type type = typeof(ReadOnlyAttribute);
                PropertyDescriptorCollection props = TypeDescriptor.GetProperties(obj);
                AttributeCollection attrs = props[propertyName].Attributes;
                FieldInfo fld = type.GetField("isReadOnly", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.CreateInstance);
                fld.SetValue(attrs[type], isReadOnly);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "提示");
            }
        } 
        #endregion

        #region 系统参数
        private void UpdateSysParam()
        {
            cb_DataSavePath.Items.Clear();
            string[] disks = Directory.GetLogicalDrives();
            for (int i = 0; i < disks.Length; i++)
                this.cb_DataSavePath.Items.Add(disks[i]);
            cb_DataSavePath.Text = PublicVar.Instance.SaveRootPath;

            ckb_SaveData.Checked = PublicVar.Instance.IsSaveData;
            ckb_SaveLog.Checked = PublicVar.Instance.IsSaveLog;
            ckb_IsDelTempData.Checked = PublicVar.Instance.IsDelTempBatteryData;

            //添加注册表节点方式实现开机自启
            RegistryKey key = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true);
            if (key.GetValue("MESAPP") == null)
                ckb_StartUp.Checked = false;
            else
                ckb_StartUp.Checked = true;

            ckb_CycleLog.Checked = PublicVar.Instance.Enable_CycleLog;
            nud_CycleTime.Value = decimal.Parse(PublicVar.Instance.CycleTime.ToString());

            ckb_ObtainParam.Checked = PublicVar.Instance.Enable_ObtainParam;

            tb_MachineNo.Text = PublicVar.Instance.MachineNo;

            nud_DayH.Value = decimal.Parse(PublicVar.Instance.DayShift.Split(':')[0]);
            nud_DayM.Value = decimal.Parse(PublicVar.Instance.DayShift.Split(':')[1]);
            nud_NightH.Value = decimal.Parse(PublicVar.Instance.NightShift.Split(':')[0]);
            nud_NightM.Value = decimal.Parse(PublicVar.Instance.NightShift.Split(':')[1]);
            
            cb_Enable_AppendPrefixForDateFolder.Checked = PublicVar.Instance.Enable_AppendPrefixForDateFolder;
        }

        private void btn_SavePar_Click(object sender, EventArgs e)
        {
            PublicVar.Instance.SaveRootPath = cb_DataSavePath.Text;
            PublicVar.Instance.IsSaveData = ckb_SaveData.Checked;
            PublicVar.Instance.IsSaveLog = ckb_SaveLog.Checked;
            PublicVar.Instance.IsDelTempBatteryData = ckb_IsDelTempData.Checked;

            PublicVar.Instance.Enable_CycleLog = ckb_CycleLog.Checked;
            PublicVar.Instance.CycleTime = int.Parse(nud_CycleTime.Value.ToString("f0"));

            PublicVar.Instance.Enable_ObtainParam = ckb_ObtainParam.Checked;

            PublicVar.Instance.MachineNo = tb_MachineNo.Text;

            PublicVar.Instance.DayShift = nud_DayH.Value + ":" + nud_DayM.Value + ":00";
            PublicVar.Instance.NightShift = nud_NightH.Value + ":" + nud_NightM.Value + ":00";

            PublicVar.Instance.Enable_AppendPrefixForDateFolder = cb_Enable_AppendPrefixForDateFolder.Checked;
            
            //添加注册表节点方式实现开机自启
            RegistryKey key = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true);
            if (ckb_StartUp.Checked)
            {
                if (key.GetValue("MESAPP") == null)
                    key.SetValue("MESAPP", Application.StartupPath + "\\MESAPP.exe");
            }
            else
            {
                if (key.GetValue("MESAPP") != null)
                    key.DeleteValue("MESAPP", false);
            }

            bool ret = PublicVar.Instance.SaveIni(PublicVar.Instance.GetConfigPath() + "SysParam\\SysParam.ini", "SysParam", true);

            if (ret)
                MessageBox.Show("保存成功！", "提示");
            else
                MessageBox.Show("保存失败！", "提示");
        } 
        #endregion

        #region MES参数
        private void UpdateMesParam()
        {
            tb_StartIP.Text = MesParam.Instance.StartIP;
            tb_EndIP.Text = MesParam.Instance.EndIP;

            lb_InsideIP.Items.Clear();
            for (int i = 0; i < MesParam.Instance.IntranetInfoDataList.Count; i++)
            {
                lb_InsideIP.Items.Add(MesParam.Instance.IntranetInfoDataList[i].NetIP + " " +
                                      MesParam.Instance.IntranetInfoDataList[i].ComputerName);
            }

            tb_ShareFolderName.Text = MesParam.Instance.ShareFolderName;
            tb_NGFolderName.Text = MesParam.Instance.NGFolderName;

            tb_UploadNGPictruePath.Text = MesParam.Instance.UploadNGPictruePath;
            ckb_UploadNGPictrue.Checked = MesParam.Instance.UploadNGPictrue;
        }

        private void btn_Search_Click(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(PingIPAsync));
            thread.IsBackground = true;
            thread.Start();
        }

        private async void PingIPAsync()
        {
            string StartIP = "", EndIP = "";
            Invoke((EventHandler)delegate
            {
                pl_MesPar.Enabled = false;

                StartIP = tb_StartIP.Text;
                EndIP = tb_EndIP.Text;
            });

            if (!IPHelper.IsIP(StartIP))
            {
                Invoke((EventHandler)delegate
                {
                    MessageBox.Show("操作失败：起始IP不合法！");
                    pl_MesPar.Enabled = true;
                });
                return;
            }

            if (!IPHelper.IsIP(EndIP))
            {
                Invoke((EventHandler)delegate
                {
                    MessageBox.Show("操作失败：结束IP不合法！");
                    pl_MesPar.Enabled = true;
                });
                return;
            }

            string[] IPArr = IPHelper.GetIPRange(StartIP, EndIP);
            Task<PingResult>[] tasks = new Task<PingResult>[IPArr.Length];
            for (int i = 0; i < IPArr.Length; i++)
            {
                tasks[i] = PingAsync(IPArr[i]);
            }

            Dictionary<string, string> LinkIPDict = new Dictionary<string, string>();
            while (tasks.Length != 0)
            {
                Task<PingResult> completedTask = await Task.WhenAny(tasks);
                tasks = tasks.Where((Task<PingResult> t) => t != completedTask).ToArray();
                PingResult pingResult = completedTask.Result;
                if (pingResult.State)
                {
                    if (!LinkIPDict.ContainsKey(pingResult.IP))
                        LinkIPDict.Add(pingResult.IP, pingResult.ComputerName);
                }
            }

            Invoke((EventHandler)delegate
            {
                treeView_SelectIP.Nodes.Clear();
                foreach (string key in LinkIPDict.Keys)
                {
                    treeView_SelectIP.Nodes.Add($"{key} {LinkIPDict[key]}");
                }

                pl_MesPar.Enabled = true;
            });
        }

        private int PingRequestNumber = 3;
        private int PingTimeOut = 300;
        private async Task<PingResult> PingAsync(string ipAddress)
        {
            try
            {
                using (Ping ping = new Ping())
                {
                    int count = PingRequestNumber;
                    bool state = false;
                    string computerName = "";
                    long roundtripTime = 0L;
                    for (int i = 0; i < count; i++)
                    {
                        PingReply reply = await ping.SendPingAsync(ipAddress, PingTimeOut);
                        roundtripTime += reply.RoundtripTime;
                        state = reply.Status == IPStatus.Success;
                    }
                    if (state)
                    {
                        IPHostEntry hostEntry = Dns.GetHostEntry(ipAddress);
                        computerName = hostEntry.HostName;
                    }
                    return new PingResult(ipAddress, state, computerName, roundtripTime / count);
                }
            }
            catch
            {
                return new PingResult(ipAddress, false, "", 0L);
            }
        }

        private void PictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            PictureBox pictureBox = sender as PictureBox;
            if (pictureBox == null) return;

            Point pt = pictureBox.PointToClient(Control.MousePosition);
            if (!pictureBox.ClientRectangle.Contains(pt))   //控件的焦点判断不了
                return;

            if (pictureBox == pb_MoveUp)
            {
                pictureBox.Image = Resources.ArrowU32_R;
            }
            else if (pictureBox == pb_MoveDown)
            {
                pictureBox.Image = Resources.ArrowD32_R;
            }
            else if (pictureBox == pb_DeleteOne)
            {
                pictureBox.Image = Resources.DeleteOne32_R;
            }
            else if (pictureBox == pb_DeleteAll)
            {
                pictureBox.Image = Resources.GDelete32_R;
            }
            else if (pictureBox == pb_Add)
            {
                pictureBox.Image = Resources.DsArrowR32_R;
            }
        }

        private void PictureBox_MouseDown(object sender, MouseEventArgs e)
        {
            PictureBox pictureBox = sender as PictureBox;
            if (pictureBox == null) return;

            if (pictureBox == pb_MoveUp)
            {
                pictureBox.Image = Resources.ArrowU32_B;
            }
            else if (pictureBox == pb_MoveDown)
            {
                pictureBox.Image = Resources.ArrowD32_B;
            }
            else if (pictureBox == pb_DeleteOne)
            {
                pictureBox.Image = Resources.DeleteOne32_B;
            }
            else if (pictureBox == pb_DeleteAll)
            {
                pictureBox.Image = Resources.GDelete32_B;
            }
            else if (pictureBox == pb_Add)
            {
                pictureBox.Image = Resources.DsArrowR32_B;
            }
        }

        private void PictureBox_MouseEnter(object sender, EventArgs e)
        {
            PictureBox pictureBox = sender as PictureBox;
            if (pictureBox == null) return;

            if (pictureBox == pb_MoveUp)
            {
                pictureBox.Image = Resources.ArrowU32_R;
            }
            else if (pictureBox == pb_MoveDown)
            {
                pictureBox.Image = Resources.ArrowD32_R;
            }
            else if (pictureBox == pb_DeleteOne)
            {
                pictureBox.Image = Resources.DeleteOne32_R;
            }
            else if (pictureBox == pb_DeleteAll)
            {
                pictureBox.Image = Resources.GDelete32_R;
            }
            else if (pictureBox == pb_Add)
            {
                pictureBox.Image = Resources.DsArrowR32_R;
            }
        }

        private void PictureBox_MouseLeave(object sender, EventArgs e)
        {
            PictureBox pictureBox = sender as PictureBox;
            if (pictureBox == null) return;

            if (pictureBox == pb_MoveUp)
            {
                pictureBox.Image = Resources.ArrowU32_B;
            }
            else if (pictureBox == pb_MoveDown)
            {
                pictureBox.Image = Resources.ArrowD32_B;
            }
            else if (pictureBox == pb_DeleteOne)
            {
                pictureBox.Image = Resources.DeleteOne32_B;
            }
            else if (pictureBox == pb_DeleteAll)
            {
                pictureBox.Image = Resources.GDelete32_B;
            }
            else if (pictureBox == pb_Add)
            {
                pictureBox.Image = Resources.DsArrowR32_B;
            }
        }

        private void PictureBox_Click(object sender, EventArgs e)
        {
            PictureBox pictureBox = sender as PictureBox;
            if (pictureBox == null) return;

            int InsideIndex = lb_InsideIP.SelectedIndex;

            if (pictureBox == pb_MoveUp)
            {
                if (InsideIndex == -1)
                {
                    MessageBox.Show("未选择需要移动的设备单元！", "提示");
                    return;
                }

                if (InsideIndex > 0)
                {
                    string item = lb_InsideIP.SelectedItem.ToString();

                    lb_InsideIP.Items.Remove(item);
                    lb_InsideIP.Items.Insert(InsideIndex - 1, item);

                    lb_InsideIP.SelectedItem = item;
                }
            }
            else if (pictureBox == pb_MoveDown)
            {
                if (InsideIndex == -1)
                {
                    MessageBox.Show("未选择需要移动的设备单元！", "提示");
                    return;
                }

                if (InsideIndex < lb_InsideIP.Items.Count - 1)
                {
                    string item = lb_InsideIP.SelectedItem.ToString();

                    lb_InsideIP.Items.Remove(item);
                    lb_InsideIP.Items.Insert(InsideIndex + 1, item);

                    lb_InsideIP.SelectedItem = item;
                }
            }
            else if (pictureBox == pb_DeleteOne)
            {
                if (InsideIndex == -1)
                {
                    MessageBox.Show("未选择需要删除的设备单元！", "提示");
                    return;
                }

                string name = lb_InsideIP.SelectedItem.ToString();

                if (MessageBox.Show($"确定删除[{name}]设备单元？", "提示", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    lb_InsideIP.Items.RemoveAt(InsideIndex);
                }
            }
            else if (pictureBox == pb_DeleteAll)
            {
                if (lb_InsideIP.Items.Count == 0)
                    return;

                if (MessageBox.Show($"确定删除全部执行模块吗？", "提示", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    lb_InsideIP.Items.Clear();
                }
            }
            else if (pictureBox == pb_Add)
            {
                List<TreeNode> CheckedNodes = TreeViewHelper.GetCheckedNodes(treeView_SelectIP);
                if (CheckedNodes.Count <= 0)
                {
                    MessageBox.Show("操作失败：未找到勾选项！");
                    return;
                }

                foreach (TreeNode treeNode in CheckedNodes)
                {
                    if (lb_InsideIP.Items.Contains(treeNode.Text))
                        continue;

                    lb_InsideIP.Items.Add(treeNode.Text);
                }

                TreeViewHelper.SetCheckedNodes(treeView_SelectIP, null, false);
            }
        }

        private void tb_StartIP_TextChanged(object sender, EventArgs e)
        {
            if (IPHelper.IsIP(tb_StartIP.Text))
            {
                tb_EndIP.Text = IPHelper.GetIPBroadcast(tb_StartIP.Text);
            }
            else
            {
                tb_EndIP.Text = "";
            }
        }

        private void btn_SaveMesPar_Click(object sender, EventArgs e)
        {
            string StartIP = tb_StartIP.Text;
            string EndIP = tb_EndIP.Text;

            if (!IPHelper.IsIP(StartIP))
            {
                MessageBox.Show("操作失败：起始IP不合法！");
                return;
            }

            if (!IPHelper.IsIP(EndIP))
            {
                MessageBox.Show("操作失败：结束IP不合法！");
                return;
            }

            MesParam.Instance.StartIP = StartIP;
            MesParam.Instance.EndIP = EndIP;

            MesParam.Instance.IntranetInfoDataList.Clear();
            for (int i = 0; i < lb_InsideIP.Items.Count; i++)
            {
                string value = lb_InsideIP.Items[i].ToString();
                int splitIndex = value.IndexOf(' ');

                IntranetInfoDataKit intranetInfoData = new IntranetInfoDataKit();
                intranetInfoData.NetIP = value.Substring(0, splitIndex);
                intranetInfoData.ComputerName = value.Substring(splitIndex + 1, value.Length - splitIndex - 1);

                MesParam.Instance.IntranetInfoDataList.Add(intranetInfoData);
            }

            MesParam.Instance.ShareFolderName = tb_ShareFolderName.Text.Trim();
            MesParam.Instance.NGFolderName = tb_NGFolderName.Text.Trim();

            MesParam.Instance.UploadNGPictruePath = tb_UploadNGPictruePath.Text.Trim();
            MesParam.Instance.UploadNGPictrue = ckb_UploadNGPictrue.Checked;

            MesParamChangeAction?.BeginInvoke(null, null);

            if (MesParam.Instance.SaveParam())
                MessageBox.Show("保存成功！", "提示");
            else
                MessageBox.Show("保存失败！", "提示");
        }
        #endregion

        private void UpdateMysqlParam()
        {
            pg_MysqlInfo.SelectedObject = MesParam.Instance.Mysqlinfo;

            cb_mysqlPath.Items.Clear();
            string[] disks = Directory.GetLogicalDrives();
            for (int i = 0; i < disks.Length; i++)
                cb_mysqlPath.Items.Add(disks[i]);

            if (cb_mysqlPath.Items.Contains(MesParam.Instance.MysqlRootPath))
                cb_mysqlPath.SelectedItem = MesParam.Instance.MysqlRootPath;
            else
            {
                if (cb_mysqlPath.Items.Count > 0)
                    cb_mysqlPath.SelectedIndex = 0;
            }

            tb_mysqlPath.Text = MesParam.Instance.MysqlPath;
            tb_mysqldumpPath.Text = MesParam.Instance.MysqldumpPath;
            ckb_EnableBackup.Checked = MesParam.Instance.Enable_MysqlBackup;
            tb_dumpPath.Text = MesParam.Instance.MysqlBackupPath;
            tb_dumpName.Text = MesParam.Instance.MysqlBackupName;
        }

        private void btn_FindPath_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cb_mysqlPath.Text.Trim()))
            {
                MessageBox.Show("路径搜索失败：mysql安装位置为空!");
                return;
            }

            tb_mysqlPath.Text = "";
            tb_mysqldumpPath.Text = "";
            btn_FindPath.Enabled = false;

            Thread thread = new Thread(FindExePath);
            thread.IsBackground = true;
            thread.Start();
        }

        private void FindExePath()
        {
            string exeName1 = "mysql.exe";
            string exeName2 = "mysqldump.exe";
            string rootPath = "";
            Invoke((EventHandler)delegate { rootPath = cb_mysqlPath.Text; });

            try
            {
                string[] directories = Directory.GetDirectories(rootPath, "*", SearchOption.TopDirectoryOnly);
                foreach (string directory in directories)
                {
                    FileAttributes attr = File.GetAttributes(directory);
                    if ((attr & FileAttributes.Hidden) != FileAttributes.Hidden)
                    {
                        string[] files = Directory.GetFiles(directory, exeName1, SearchOption.AllDirectories);
                        foreach (string file1 in files)
                        {
                            if (string.Equals(Path.GetFileName(file1), exeName1, StringComparison.Ordinal))
                            {
                                string mysqlPath = files[0];
                                Invoke((EventHandler)delegate { tb_mysqlPath.Text = mysqlPath; });

                                files = Directory.GetFiles(directory, exeName2, SearchOption.AllDirectories);
                                foreach (string file2 in files)
                                {
                                    if (string.Equals(Path.GetFileName(file2), exeName2, StringComparison.Ordinal))
                                    {
                                        string mysqldumpPath = files[0];
                                        Invoke((EventHandler)delegate { tb_mysqldumpPath.Text = mysqldumpPath; });

                                        MessageBox.Show("路径搜索成功！");
                                        return;
                                    }
                                }
                            }
                        }
                    }
                }

                MessageBox.Show("路径搜索失败！");
            }
            catch (Exception ex)
            {
                MessageBox.Show("路径搜索失败：" + ex.Message);
            }
            finally
            {
                Invoke((EventHandler)delegate { btn_FindPath.Enabled = true; });
            }
        }

        private void btn_Folder_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
            if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
            {
                string directory = folderBrowserDialog.SelectedPath;
                tb_dumpPath.Text = directory;
            }
        }

        private void btn_SaveMysql_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tb_mysqldumpPath.Text.Trim()))
            {
                MessageBox.Show("参数保存失败：mysqldump.exe路径为空!");
                return;
            }

            if (string.IsNullOrEmpty(tb_mysqlPath.Text.Trim()))
            {
                MessageBox.Show("参数保存失败：mysql.exe路径为空!");
                return;
            }

            if (string.IsNullOrEmpty(tb_dumpPath.Text.Trim()))
            {
                MessageBox.Show("参数保存失败：备份路径为空!");
                return;
            }

            if (string.IsNullOrEmpty(tb_dumpName.Text.Trim()))
            {
                MessageBox.Show("参数保存失败：备份文件名为空!");
                return;
            }

            MesParam.Instance.MysqlRootPath = cb_mysqlPath.Text.Trim();
            MesParam.Instance.MysqldumpPath = tb_mysqldumpPath.Text.Trim();
            MesParam.Instance.MysqlPath = tb_mysqlPath.Text.Trim();
            MesParam.Instance.Enable_MysqlBackup = ckb_EnableBackup.Checked;
            MesParam.Instance.MysqlBackupPath = tb_dumpPath.Text.Trim();
            MesParam.Instance.MysqlBackupName = tb_dumpName.Text.Trim();

            if (MesParam.Instance.SaveParam())
                MessageBox.Show("保存成功！", "提示");
            else
                MessageBox.Show("保存失败！", "提示");
        }

        private void btn_Backup_Click(object sender, EventArgs e)
        {
            try
            {
                MysqlInfo mysqlInfo = (MysqlInfo)pg_MysqlInfo.SelectedObject;
                if (mysqlInfo == null)
                {
                    MessageBox.Show("数据库备份失败：mysql通讯信息为空!");
                    return;
                }

                if (string.IsNullOrEmpty(tb_mysqldumpPath.Text.Trim()))
                {
                    MessageBox.Show("数据库备份失败：mysqldump.exe路径为空!");
                    return;
                }

                if (string.IsNullOrEmpty(tb_dumpPath.Text.Trim()))
                {
                    MessageBox.Show("数据库备份失败：备份路径为空!");
                    return;
                }

                if (string.IsNullOrEmpty(tb_dumpName.Text.Trim()))
                {
                    MessageBox.Show("数据库备份失败：备份文件名为空!");
                    return;
                }

                string mysqldumpPath = Path.GetDirectoryName(tb_mysqldumpPath.Text.Trim());
                string backupPath = tb_dumpPath.Text.Trim() + "\\" + tb_dumpName.Text.Trim() + ".sql";

                if (MysqlModule.BackupDatabase(mysqldumpPath, mysqlInfo, backupPath))
                    MessageBox.Show("数据库备份成功！");
                else
                    MessageBox.Show("数据库备份失败！");
            }
            catch (Exception ex)
            {
                MessageBox.Show("数据库备份失败:" + ex.Message);
            }
        }

        private void btn_Restore_Click(object sender, EventArgs e)
        {
            try
            {
                MysqlInfo mysqlInfo = (MysqlInfo)pg_MysqlInfo.SelectedObject;
                if (mysqlInfo == null)
                {
                    MessageBox.Show("数据库备份失败：mysql通讯信息为空!");
                    return;
                }

                if (string.IsNullOrEmpty(tb_mysqlPath.Text.Trim()))
                {
                    MessageBox.Show("数据库备份失败：mysql.exe路径为空!");
                    return;
                }

                string mysqlPath = Path.GetDirectoryName(tb_mysqlPath.Text.Trim());

                OpenFileDialog openFileDialog = new OpenFileDialog();
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string directory = openFileDialog.FileName;

                    DialogResult result = MessageBox.Show("您是否真的想覆盖以前的数据库吗？那么以前的数据库数据将丢失！", "提示",
                                                          MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (result == DialogResult.Yes)
                    {
                        if (MysqlModule.RestoreDatabase(mysqlPath, mysqlInfo, directory))
                            MessageBox.Show("数据库还原成功！");
                        else
                            MessageBox.Show("数据库还原失败！");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("数据库还原失败:" + ex.Message);
            }
        }
    }
}
