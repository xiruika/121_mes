using DataSet;
using Enity;
using MesMoudle;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MESAPP
{
    public partial class IAddrSetForm : CustomControl.CustomForm
    {
        public IAddrSetForm()
        {
            InitializeComponent();
        }

        private void IAddrSetForm_Load(object sender, EventArgs e)
        {
            tb_UserLoginVerify.Text = MesParam.Instance.UserLoginVerifyIAddr;
            tb_ObtainProceInfo.Text = MesParam.Instance.ObtainProcessingInfoIAddr;
            tb_MachStatusReport.Text = MesParam.Instance.MachStatusReportIAddr;
            tb_MachAlarmReport.Text = MesParam.Instance.MachAlarmReportIAddr;
            tb_FeedingReport.Text = MesParam.Instance.FeedingReportIAddr;
            tb_UnloadReport.Text = MesParam.Instance.UnloadReportIAddr;
            tb_ComponentInstall.Text = MesParam.Instance.ComponentInstallationIAddr;
            tb_ComponentRemoval.Text = MesParam.Instance.ComponentRemovalIAddr;
            tb_ToolingUsage.Text = MesParam.Instance.ToolingUsageIAddr;
            tb_InboundCheck.Text = MesParam.Instance.InboundCheckAndDataIAddr;
            tb_OutboundCheck.Text = MesParam.Instance.OutboundCheckAndDataIAddr;
            tb_MachProcParColl.Text = MesParam.Instance.MachProcParamCollectIAddr;

            tb_MqAddress.Text = MesParam.Instance.MqAddress;
            tb_MqPort.Text = MesParam.Instance.MqPort.ToString();
            tb_MqUserID.Text = MesParam.Instance.MqUserID;
            tb_MqPassword.Text = MesParam.Instance.MqPassword;
            tb_ExchangeName.Text = MesParam.Instance.ExchangeName;
            tb_MqQueueName.Text = MesParam.Instance.MqQueueName;

            nud_StateTimeSpan.Value = decimal.Parse(MesParam.Instance.UploadStateTimeSpan.ToString());
            nud_UsageTimeSpan.Value = decimal.Parse(MesParam.Instance.UploadToolUsageTimeSpan.ToString());
            ckb_OfflineUpload.Checked = MesParam.Instance.OfflineDataUploadFlag;
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            MesParam.Instance.UserLoginVerifyIAddr = tb_UserLoginVerify.Text.Trim();
            MesParam.Instance.ObtainProcessingInfoIAddr = tb_ObtainProceInfo.Text.Trim();
            MesParam.Instance.MachStatusReportIAddr = tb_MachStatusReport.Text.Trim();
            MesParam.Instance.MachAlarmReportIAddr = tb_MachAlarmReport.Text.Trim();
            MesParam.Instance.FeedingReportIAddr = tb_FeedingReport.Text.Trim();
            MesParam.Instance.UnloadReportIAddr = tb_UnloadReport.Text.Trim();
            MesParam.Instance.ComponentInstallationIAddr = tb_ComponentInstall.Text.Trim();
            MesParam.Instance.ComponentRemovalIAddr = tb_ComponentRemoval.Text.Trim();
            MesParam.Instance.ToolingUsageIAddr = tb_ToolingUsage.Text.Trim();
            MesParam.Instance.InboundCheckAndDataIAddr = tb_InboundCheck.Text.Trim();
            MesParam.Instance.OutboundCheckAndDataIAddr = tb_OutboundCheck.Text.Trim(); 
            MesParam.Instance.MachProcParamCollectIAddr = tb_MachProcParColl.Text.Trim(); 

            MesParam.Instance.MqAddress = tb_MqAddress.Text.Trim();
            MesParam.Instance.MqPort = int.Parse(tb_MqPort.Text.Trim());
            MesParam.Instance.MqUserID = tb_MqUserID.Text.Trim(); ;
            MesParam.Instance.MqPassword = tb_MqPassword.Text.Trim();
            MesParam.Instance.ExchangeName = tb_ExchangeName.Text.Trim();
            MesParam.Instance.MqQueueName = tb_MqQueueName.Text.Trim();

            MesParam.Instance.UploadStateTimeSpan = double.Parse(nud_StateTimeSpan.Value.ToString());
            MesParam.Instance.UploadToolUsageTimeSpan = double.Parse(nud_UsageTimeSpan.Value.ToString());
            MesParam.Instance.OfflineDataUploadFlag = ckb_OfflineUpload.Checked;

            if (MesParam.Instance.SaveParam())
                MessageBox.Show("保存成功！", "提示");
            else
                MessageBox.Show("保存失败！", "提示");
        }

        private void btn_BatteryNGCodeSet_Click(object sender, EventArgs e)
        {
            var collect = Application.OpenForms[nameof(BatteryNGCodeSetForm)];
            if (collect != null)
            {
                if (collect.WindowState == FormWindowState.Minimized)
                    collect.WindowState = FormWindowState.Normal;

                if (!collect.Visible)
                    collect.Visible = true;

                return;
            }

            BatteryNGCodeSetForm dlg = new BatteryNGCodeSetForm();
            dlg.StartPosition = FormStartPosition.CenterScreen;
            dlg.Show();
        }
    }
}
