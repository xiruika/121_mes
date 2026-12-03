using ComControl;
using ComModule;
using CustomControl;
using DataSet;
using Enity;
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

namespace ConfigModule
{
    public partial class ConfigForm : CustomForm
    {
        private EndPort[] EndPorts;
        private int EndPortIndex = -1;
        private int UnitListIndex = -1;
        private int UnitSelectIndex = -1;

        public ConfigForm()
        {
            PassWordForm dlg = new PassWordForm();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                InitializeComponent();

                EndPorts = new EndPort[2];
                EndPorts[0] = new EndPort_Signal("信号读取端口");
                EndPorts[0].SetPath("Com_Signal");
                EndPorts[1] = new EndPort_Mes("MES流程端口");
                EndPorts[1].SetPath("Com_Mes");

                for (int i = 0; i < EndPorts.Length; i++)
                    EndPorts[i].Load();
            }
            else
            {
                this.Close();
            }
        }

        private void ConfigForm_Load(object sender, EventArgs e)
        {
            btn_Set.PerformClick();
        }

        private void cb_ComPort_SelectedIndexChanged(object sender, EventArgs e)
        {
            EndPortIndex = cb_ComPort.SelectedIndex;
            if (EndPortIndex == -1) return;

            try
            {
                //PLCInfo参数显示
                EndPort port = EndPorts[EndPortIndex];
                pg_PlcInfo.SelectedObject = port.PLCInfo;

                //通讯执行单元列表显示
                UnitSelectIndex = -1;
                treeView_SelectFunc.Nodes.Clear();
                for (int i = 0; i < port.ComUnits.Count; i++)
                {
                    TreeNode node = new TreeNode();
                    node.Text = port.ComUnits[i].CurName;
                    node.Tag = port.ComUnits[i];

                    treeView_SelectFunc.Nodes.Add(node);
                }

                if (treeView_SelectFunc.Nodes.Count > 0)
                    treeView_SelectFunc.SelectedNode = treeView_SelectFunc.Nodes[0];
                else
                    pg_AddrInfo.SelectedObject = null;

                //获取通讯单元的类型
                List<Type> types = ComFactory.EnumComUnitAssembly();

                //确定当前端口的类型
                EEndPortType curPortType = EEndPortType.Signal;
                Attribute attrPort = port.GetType().GetCustomAttribute(typeof(EndportTypeAttribute));
                if (attrPort is EndportTypeAttribute attributePort)
                    curPortType = attributePort.PortType;

                UnitListIndex = -1;
                treeView_FuncList.Nodes.Clear();
                foreach (Type type in types)
                {
                    Attribute attr = type.GetCustomAttribute(typeof(ComUnitAttribute));
                    if (attr is ComUnitAttribute attribute)
                    {
                        //通讯单元功能用处与端口一致的加入列表
                        if (attribute.PortType != curPortType)
                            continue;

                        TreeNode node = new TreeNode();
                        node.Text = attribute.Description;
                        node.Tag = type;

                        treeView_FuncList.Nodes.Add(node);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "提示");
            }
        }

        private void pg_PlcInfo_PropertyValueChanged(object s, PropertyValueChangedEventArgs e)
        {
            Type type = e.ChangedItem.GetType();
            PropertyInfo propertyInfo = type.GetProperty("PropertyName");
            string propertyName = (string)propertyInfo.GetValue(e.ChangedItem);

            PropertyGrid propertyGrid = s as PropertyGrid;
            EthernetStruct plcInfo = propertyGrid?.SelectedObject as EthernetStruct;

            switch (propertyName)
            {
                case nameof(plcInfo.PlcType):
                    {
                        if (plcInfo.PlcType != (EPLCType)e.OldValue)
                        {
                            foreach (var item in EndPorts[EndPortIndex].ComUnits)
                            {
                                item.InitAddrInfo(plcInfo.PlcType);
                            }

                            if (pg_AddrInfo.SelectedObject != null)
                                pg_AddrInfo.Refresh();
                        }
                    }
                    break;
                default:
                    break;
            }
        }

        private void treeView_SelectFunc_AfterSelect(object sender, TreeViewEventArgs e)
        {
            try
            {
                UnitSelectIndex = treeView_SelectFunc.Nodes.IndexOf(e.Node);
                pg_AddrInfo.SelectedObject = e.Node.Tag;

                //Type type = e.Node.Tag.GetType();
                //PropertyInfo[] infos = type.GetProperties();
                //foreach (var item in infos)
                //{
                //    if (item.PropertyType == typeof(AddrInfo))
                //    {
                //        type = item.GetValue(e.Node.Tag).GetType();
                //        if (type == typeof(AddrInfo_OMRON_FINS))
                //        {
                //            AddrInfo_OMRON_FINS addrInfo = (AddrInfo_OMRON_FINS)item.GetValue(e.Node.Tag);
                //            if (addrInfo.StorageType.ToString() == EStorageType_OMRON_FINS.CHAR.ToString())
                //            {
                //                SetPropertyVisibility(addrInfo, nameof(addrInfo.AddressBit), false);
                //                SetPropertyVisibility(addrInfo, nameof(addrInfo.DataType), false);
                //            }
                //            else
                //            {
                //                SetPropertyVisibility(addrInfo, nameof(addrInfo.AddressBit), true);
                //                SetPropertyVisibility(addrInfo, nameof(addrInfo.DataType), true);
                //            }

                //            return;
                //        }
                //    }
                //}

                //pg_AddrInfo.ExpandAllGridItems();    //展开
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "提示");
            }
        }

        private void treeView_FuncList_AfterSelect(object sender, TreeViewEventArgs e)
        {
            UnitListIndex = treeView_FuncList.Nodes.IndexOf(e.Node);
        }

        private void pg_AddrInfo_PropertyValueChanged(object s, PropertyValueChangedEventArgs e)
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
        }

        private void pb_AddComUnit_Click(object sender, EventArgs e)
        {
            try
            {
                if (UnitListIndex == -1)
                {
                    MessageBox.Show("未选择需要添加的通讯单元！", "提示");
                    return;
                }

                Type type = treeView_FuncList.Nodes[UnitListIndex].Tag as Type;
                if (type == null)
                {
                    MessageBox.Show("当前选中通讯单元不包含对应类型！", "提示");
                    return;
                }

                ConstructorInfo constructorInfo = type.GetConstructor(new Type[] { });
                if (constructorInfo != null)
                {
                    ComUnit unit = (ComUnit)Activator.CreateInstance(type);

                    EPLCType plcType = EndPorts[EndPortIndex].PLCInfo.PlcType;
                    unit.InitAddrInfo(plcType);

                    EndPorts[EndPortIndex].ComUnits.Add(unit);

                    TreeNode node = new TreeNode();
                    node.Text = unit.CurName;
                    node.Tag = unit;

                    treeView_SelectFunc.Nodes.Add(node);
                    treeView_SelectFunc.SelectedNode = node;
                }
                else
                {
                    MessageBox.Show("当前选中通讯单元不包含无参构造函数！", "提示");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "提示");
            }
        }

        private void PictureBox_Click(object sender, EventArgs e)
        {
            PictureBox pictureBox = sender as PictureBox;
            if (pictureBox == null) return;

            if (pictureBox == pb_MoveUp)
            {
                if (UnitSelectIndex == -1)
                {
                    MessageBox.Show("未选择需要上移的执行模块！", "提示");
                    return;
                }

                if (UnitSelectIndex > 0)
                {
                    int index = UnitSelectIndex;      //移除子项时会触发重新选择事件，需先将索引过渡
                    ComUnit comUnit = EndPorts[EndPortIndex].ComUnits[index];
                    EndPorts[EndPortIndex].ComUnits.Remove(comUnit);
                    EndPorts[EndPortIndex].ComUnits.Insert(index - 1, comUnit);

                    TreeNode treeNode = treeView_SelectFunc.Nodes[index];
                    treeView_SelectFunc.Nodes.Remove(treeNode);
                    treeView_SelectFunc.Nodes.Insert(index - 1, treeNode);

                    treeView_SelectFunc.SelectedNode = treeNode;
                }
            }
            else if (pictureBox == pb_MoveDown)
            {
                if (UnitSelectIndex == -1)
                {
                    MessageBox.Show("未选择需要下移的执行模块！", "提示");
                    return;
                }

                if (UnitSelectIndex < treeView_SelectFunc.Nodes.Count - 1)
                {
                    int index = UnitSelectIndex;      //移除子项时会触发重新选择事件，需先将索引过渡
                    ComUnit comUnit = EndPorts[EndPortIndex].ComUnits[index];
                    EndPorts[EndPortIndex].ComUnits.Remove(comUnit);
                    EndPorts[EndPortIndex].ComUnits.Insert(index + 1, comUnit);

                    TreeNode treeNode = treeView_SelectFunc.Nodes[index];
                    treeView_SelectFunc.Nodes.Remove(treeNode);
                    treeView_SelectFunc.Nodes.Insert(index + 1, treeNode);

                    treeView_SelectFunc.SelectedNode = treeNode;
                }
            }
            else if (pictureBox == pb_DeleteOne)
            {
                if (UnitSelectIndex == -1)
                {
                    MessageBox.Show("未选择需要删除的执行模块！", "提示");
                    return;
                }

                string name = treeView_SelectFunc.Nodes[UnitSelectIndex].Text;

                if (MessageBox.Show($"确定删除[{name}]执行模块吗？", "提示", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    int index = UnitSelectIndex;
                    treeView_SelectFunc.Nodes.RemoveAt(index);
                    EndPorts[EndPortIndex].ComUnits.RemoveAt(index);

                    if (treeView_SelectFunc.Nodes.Count == 0)
                    {
                        UnitSelectIndex = -1;
                        pg_AddrInfo.SelectedObject = null;
                    }
                }
            }
            else if (pictureBox == pb_DeleteAll)
            {
                if (treeView_SelectFunc.Nodes.Count == 0)
                    return;

                if (MessageBox.Show($"确定删除全部执行模块吗？", "提示", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    treeView_SelectFunc.Nodes.Clear();
                    EndPorts[EndPortIndex].ComUnits.Clear();

                    UnitSelectIndex = -1;
                    pg_AddrInfo.SelectedObject = null;
                }
            }
        }

        private void PictureBox_MouseEnter(object sender, EventArgs e)
        {
            PictureBox pictureBox = sender as PictureBox;
            if (pictureBox == null) return;

            if (pictureBox == pb_AddComUnit)
            {
                pictureBox.Image = ConfigModule.Properties.Resources.DsArrowU32_R;
            }
            else if (pictureBox == pb_MoveUp)
            {
                pictureBox.Image = ConfigModule.Properties.Resources.ArrowU32_R;
            }
            else if (pictureBox == pb_MoveDown)
            {
                pictureBox.Image = ConfigModule.Properties.Resources.ArrowD32_R;
            }
            else if (pictureBox == pb_DeleteOne)
            {
                pictureBox.Image = ConfigModule.Properties.Resources.DeleteOne32_R;
            }
            else if (pictureBox == pb_DeleteAll)
            {
                pictureBox.Image = ConfigModule.Properties.Resources.GDelete32_R;
            }
        }

        private void PictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            PictureBox pictureBox = sender as PictureBox;
            if (pictureBox == null) return;

            Point pt = pictureBox.PointToClient(Control.MousePosition);
            if (!pictureBox.ClientRectangle.Contains(pt))   //控件的焦点判断不了
                return;

            if (pictureBox == pb_AddComUnit)
            {
                pictureBox.Image = ConfigModule.Properties.Resources.DsArrowU32_R;
            }
            else if (pictureBox == pb_MoveUp)
            {
                pictureBox.Image = ConfigModule.Properties.Resources.ArrowU32_R;
            }
            else if (pictureBox == pb_MoveDown)
            {
                pictureBox.Image = ConfigModule.Properties.Resources.ArrowD32_R;
            }
            else if (pictureBox == pb_DeleteOne)
            {
                pictureBox.Image = ConfigModule.Properties.Resources.DeleteOne32_R;
            }
            else if (pictureBox == pb_DeleteAll)
            {
                pictureBox.Image = ConfigModule.Properties.Resources.GDelete32_R;
            }
        }

        private void PictureBox_MouseDown(object sender, MouseEventArgs e)
        {
            PictureBox pictureBox = sender as PictureBox;
            if (pictureBox == null) return;

            if (pictureBox == pb_AddComUnit)
            {
                pictureBox.Image = ConfigModule.Properties.Resources.DsArrowU32_B;
            }
            else if (pictureBox == pb_MoveUp)
            {
                pictureBox.Image = ConfigModule.Properties.Resources.ArrowU32_B;
            }
            else if (pictureBox == pb_MoveDown)
            {
                pictureBox.Image = ConfigModule.Properties.Resources.ArrowD32_B;
            }
            else if (pictureBox == pb_DeleteOne)
            {
                pictureBox.Image = ConfigModule.Properties.Resources.DeleteOne32_B;
            }
            else if (pictureBox == pb_DeleteAll)
            {
                pictureBox.Image = ConfigModule.Properties.Resources.GDelete32_B;
            }
        }

        private void PictureBox_MouseLeave(object sender, EventArgs e)
        {
            PictureBox pictureBox = sender as PictureBox;
            if (pictureBox == null) return;

            if (pictureBox == pb_AddComUnit)
            {
                pictureBox.Image = ConfigModule.Properties.Resources.DsArrowU32_B;
            }
            else if (pictureBox == pb_MoveUp)
            {
                pictureBox.Image = ConfigModule.Properties.Resources.ArrowU32_B;
            }
            else if (pictureBox == pb_MoveDown)
            {
                pictureBox.Image = ConfigModule.Properties.Resources.ArrowD32_B;
            }
            else if (pictureBox == pb_DeleteOne)
            {
                pictureBox.Image = ConfigModule.Properties.Resources.DeleteOne32_B;
            }
            else if (pictureBox == pb_DeleteAll)
            {
                pictureBox.Image = ConfigModule.Properties.Resources.GDelete32_B;
            }
        }

        private void btn_SaveCom_Click(object sender, EventArgs e)
        {
            bool ret = true;

            try
            {
                if (EndPortIndex == -1 && !cb_SynSaveCom.Checked)
                {
                    MessageBox.Show("未选择需要保存的通讯端口！", "提示");
                    return;
                }

                int startIndex = EndPortIndex;
                int endIndex = EndPortIndex + 1;

                if (cb_SynSaveCom.Checked)
                {
                    startIndex = 0;
                    endIndex = EndPorts.Length;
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

                for (int k = startIndex; k < endIndex; k++)
                {
                    EndPort item = EndPorts[k];
                    item.SetPath(item.FileName);

                    ret = item.Save() && ret;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "提示");
                return;
            }

            if (ret)
                MessageBox.Show("保存成功！", "提示");
            else
                MessageBox.Show("保存失败！", "提示");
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

        private ComToolControl ComTool;
        private void Button_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            MoveSidePanel(btn);

            EthernetStruct info = new EthernetStruct();

            if (btn == btn_Set)
            {
                if (!pl_Set.Visible)
                    pl_Set.Visible = true;

                if (cb_ComPort.Items.Count == 0)
                {
                    for (int i = 0; i < EndPorts.Length; i++)
                        cb_ComPort.Items.Add(EndPorts[i].CurName);

                    if (cb_ComPort.Items.Count > 0)
                        cb_ComPort.SelectedIndex = 0;
                }
            }
        }
    }
}
