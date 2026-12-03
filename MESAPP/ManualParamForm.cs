using Enity;
using MesMoudle;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MESAPP
{
    public partial class ManualParamForm : CustomControl.CustomForm
    {
        public event Action<object, object> SaveEvent = null;
        public event Action<object, object> ExitEvent = null;

        public void OnSave(object e)
        {
            SaveEvent?.Invoke(this, e);
        }

        public void OnExit(object e)
        {
            ExitEvent?.Invoke(this, e);
        }

        private ObtainProcessParDataKit obtainProcessParData;

        public ManualParamForm(object obj)
        {
            InitializeComponent();

            if (obj == null)
                obtainProcessParData = new ObtainProcessParDataKit();
            else
                obtainProcessParData = obj as ObtainProcessParDataKit;

            nud_01_1.Value = decimal.Parse(obtainProcessParData.AnoTier_Std.ToString());
            nud_01_2.Value = decimal.Parse(obtainProcessParData.AnoTier_Max.ToString());
            nud_01_3.Value = decimal.Parse(obtainProcessParData.AnoTier_Min.ToString());
            nud_02_1.Value = decimal.Parse(obtainProcessParData.CatTier_Std.ToString());
            nud_02_2.Value = decimal.Parse(obtainProcessParData.CatTier_Max.ToString());
            nud_02_3.Value = decimal.Parse(obtainProcessParData.CatTier_Min.ToString());

            nud_41_1.Value = decimal.Parse(obtainProcessParData.AnoToCat_LtUp_Up_Std.ToString());
            nud_41_2.Value = decimal.Parse(obtainProcessParData.AnoToCat_LtUp_Up_Max.ToString());
            nud_41_3.Value = decimal.Parse(obtainProcessParData.AnoToCat_LtUp_Up_Min.ToString());
            nud_42_1.Value = decimal.Parse(obtainProcessParData.AnoToCat_LtUp_Lt_Std.ToString());
            nud_42_2.Value = decimal.Parse(obtainProcessParData.AnoToCat_LtUp_Lt_Max.ToString());
            nud_42_3.Value = decimal.Parse(obtainProcessParData.AnoToCat_LtUp_Lt_Min.ToString());
            nud_43_1.Value = decimal.Parse(obtainProcessParData.AnoToCat_RtUp_Up_Std.ToString());
            nud_43_2.Value = decimal.Parse(obtainProcessParData.AnoToCat_RtUp_Up_Max.ToString());
            nud_43_3.Value = decimal.Parse(obtainProcessParData.AnoToCat_RtUp_Up_Min.ToString());
            nud_44_1.Value = decimal.Parse(obtainProcessParData.AnoToCat_RtUp_Rt_Std.ToString());
            nud_44_2.Value = decimal.Parse(obtainProcessParData.AnoToCat_RtUp_Rt_Max.ToString());
            nud_44_3.Value = decimal.Parse(obtainProcessParData.AnoToCat_RtUp_Rt_Min.ToString());
            nud_45_1.Value = decimal.Parse(obtainProcessParData.AnoToCat_LtDo_Do_Std.ToString());
            nud_45_2.Value = decimal.Parse(obtainProcessParData.AnoToCat_LtDo_Do_Max.ToString());
            nud_45_3.Value = decimal.Parse(obtainProcessParData.AnoToCat_LtDo_Do_Min.ToString());
            nud_46_1.Value = decimal.Parse(obtainProcessParData.AnoToCat_LtDo_Lt_Std.ToString());
            nud_46_2.Value = decimal.Parse(obtainProcessParData.AnoToCat_LtDo_Lt_Max.ToString());
            nud_46_3.Value = decimal.Parse(obtainProcessParData.AnoToCat_LtDo_Lt_Min.ToString());
            nud_47_1.Value = decimal.Parse(obtainProcessParData.AnoToCat_RtDo_Do_Std.ToString());
            nud_47_2.Value = decimal.Parse(obtainProcessParData.AnoToCat_RtDo_Do_Max.ToString());
            nud_47_3.Value = decimal.Parse(obtainProcessParData.AnoToCat_RtDo_Do_Min.ToString());
            nud_48_1.Value = decimal.Parse(obtainProcessParData.AnoToCat_RtDo_Rt_Std.ToString());
            nud_48_2.Value = decimal.Parse(obtainProcessParData.AnoToCat_RtDo_Rt_Max.ToString());
            nud_48_3.Value = decimal.Parse(obtainProcessParData.AnoToCat_RtDo_Rt_Min.ToString());
            
            nud_49_1.Value = decimal.Parse(obtainProcessParData.CatToSepa_LtUp_Up_Std.ToString());
            nud_49_2.Value = decimal.Parse(obtainProcessParData.CatToSepa_LtUp_Up_Max.ToString());
            nud_49_3.Value = decimal.Parse(obtainProcessParData.CatToSepa_LtUp_Up_Min.ToString());
            nud_50_1.Value = decimal.Parse(obtainProcessParData.CatToSepa_LtUp_Lt_Std.ToString());
            nud_50_2.Value = decimal.Parse(obtainProcessParData.CatToSepa_LtUp_Lt_Max.ToString());
            nud_50_3.Value = decimal.Parse(obtainProcessParData.CatToSepa_LtUp_Lt_Min.ToString());
            nud_51_1.Value = decimal.Parse(obtainProcessParData.CatToSepa_RtUp_Up_Std.ToString());
            nud_51_2.Value = decimal.Parse(obtainProcessParData.CatToSepa_RtUp_Up_Max.ToString());
            nud_51_3.Value = decimal.Parse(obtainProcessParData.CatToSepa_RtUp_Up_Min.ToString());
            nud_52_1.Value = decimal.Parse(obtainProcessParData.CatToSepa_RtUp_Rt_Std.ToString());
            nud_52_2.Value = decimal.Parse(obtainProcessParData.CatToSepa_RtUp_Rt_Max.ToString());
            nud_52_3.Value = decimal.Parse(obtainProcessParData.CatToSepa_RtUp_Rt_Min.ToString());
            nud_53_1.Value = decimal.Parse(obtainProcessParData.CatToSepa_LtDo_Do_Std.ToString());
            nud_53_2.Value = decimal.Parse(obtainProcessParData.CatToSepa_LtDo_Do_Max.ToString());
            nud_53_3.Value = decimal.Parse(obtainProcessParData.CatToSepa_LtDo_Do_Min.ToString());
            nud_54_1.Value = decimal.Parse(obtainProcessParData.CatToSepa_LtDo_Lt_Std.ToString());
            nud_54_2.Value = decimal.Parse(obtainProcessParData.CatToSepa_LtDo_Lt_Max.ToString());
            nud_54_3.Value = decimal.Parse(obtainProcessParData.CatToSepa_LtDo_Lt_Min.ToString());
            nud_55_1.Value = decimal.Parse(obtainProcessParData.CatToSepa_RtDo_Do_Std.ToString());
            nud_55_2.Value = decimal.Parse(obtainProcessParData.CatToSepa_RtDo_Do_Max.ToString());
            nud_55_3.Value = decimal.Parse(obtainProcessParData.CatToSepa_RtDo_Do_Min.ToString());
            nud_56_1.Value = decimal.Parse(obtainProcessParData.CatToSepa_RtDo_Rt_Std.ToString());
            nud_56_2.Value = decimal.Parse(obtainProcessParData.CatToSepa_RtDo_Rt_Max.ToString());
            nud_56_3.Value = decimal.Parse(obtainProcessParData.CatToSepa_RtDo_Rt_Min.ToString());
        }

        private void btn_SaveParam_Click(object sender, EventArgs e)
        {
            obtainProcessParData.AnoTier_Std = int.Parse(nud_01_1.Value.ToString("f0"));
            obtainProcessParData.AnoTier_Max = int.Parse(nud_01_2.Value.ToString("f0"));
            obtainProcessParData.AnoTier_Min = int.Parse(nud_01_3.Value.ToString("f0"));
            obtainProcessParData.CatTier_Std = int.Parse(nud_02_1.Value.ToString("f0"));
            obtainProcessParData.CatTier_Max = int.Parse(nud_02_2.Value.ToString("f0"));
            obtainProcessParData.CatTier_Min = int.Parse(nud_02_3.Value.ToString("f0"));

            obtainProcessParData.AnoToCat_LtUp_Up_Std = double.Parse(nud_41_1.Value.ToString("f2"));
            obtainProcessParData.AnoToCat_LtUp_Up_Max = double.Parse(nud_41_2.Value.ToString("f2"));
            obtainProcessParData.AnoToCat_LtUp_Up_Min = double.Parse(nud_41_3.Value.ToString("f2"));
            obtainProcessParData.AnoToCat_LtUp_Lt_Std = double.Parse(nud_42_1.Value.ToString("f2"));
            obtainProcessParData.AnoToCat_LtUp_Lt_Max = double.Parse(nud_42_2.Value.ToString("f2"));
            obtainProcessParData.AnoToCat_LtUp_Lt_Min = double.Parse(nud_42_3.Value.ToString("f2"));
            obtainProcessParData.AnoToCat_RtUp_Up_Std = double.Parse(nud_43_1.Value.ToString("f2"));
            obtainProcessParData.AnoToCat_RtUp_Up_Max = double.Parse(nud_43_2.Value.ToString("f2"));
            obtainProcessParData.AnoToCat_RtUp_Up_Min = double.Parse(nud_43_3.Value.ToString("f2"));
            obtainProcessParData.AnoToCat_RtUp_Rt_Std = double.Parse(nud_44_1.Value.ToString("f2"));
            obtainProcessParData.AnoToCat_RtUp_Rt_Max = double.Parse(nud_44_2.Value.ToString("f2"));
            obtainProcessParData.AnoToCat_RtUp_Rt_Min = double.Parse(nud_44_3.Value.ToString("f2"));
            obtainProcessParData.AnoToCat_LtDo_Do_Std = double.Parse(nud_45_1.Value.ToString("f2"));
            obtainProcessParData.AnoToCat_LtDo_Do_Max = double.Parse(nud_45_2.Value.ToString("f2"));
            obtainProcessParData.AnoToCat_LtDo_Do_Min = double.Parse(nud_45_3.Value.ToString("f2"));
            obtainProcessParData.AnoToCat_LtDo_Lt_Std = double.Parse(nud_46_1.Value.ToString("f2"));
            obtainProcessParData.AnoToCat_LtDo_Lt_Max = double.Parse(nud_46_2.Value.ToString("f2"));
            obtainProcessParData.AnoToCat_LtDo_Lt_Min = double.Parse(nud_46_3.Value.ToString("f2"));
            obtainProcessParData.AnoToCat_RtDo_Do_Std = double.Parse(nud_47_1.Value.ToString("f2"));
            obtainProcessParData.AnoToCat_RtDo_Do_Max = double.Parse(nud_47_2.Value.ToString("f2"));
            obtainProcessParData.AnoToCat_RtDo_Do_Min = double.Parse(nud_47_3.Value.ToString("f2"));
            obtainProcessParData.AnoToCat_RtDo_Rt_Std = double.Parse(nud_48_1.Value.ToString("f2"));
            obtainProcessParData.AnoToCat_RtDo_Rt_Max = double.Parse(nud_48_2.Value.ToString("f2"));
            obtainProcessParData.AnoToCat_RtDo_Rt_Min = double.Parse(nud_48_3.Value.ToString("f2"));

            obtainProcessParData.CatToSepa_LtUp_Up_Std = double.Parse(nud_49_1.Value.ToString("f2"));
            obtainProcessParData.CatToSepa_LtUp_Up_Max = double.Parse(nud_49_2.Value.ToString("f2"));
            obtainProcessParData.CatToSepa_LtUp_Up_Min = double.Parse(nud_49_3.Value.ToString("f2"));
            obtainProcessParData.CatToSepa_LtUp_Lt_Std = double.Parse(nud_50_1.Value.ToString("f2"));
            obtainProcessParData.CatToSepa_LtUp_Lt_Max = double.Parse(nud_50_2.Value.ToString("f2"));
            obtainProcessParData.CatToSepa_LtUp_Lt_Min = double.Parse(nud_50_3.Value.ToString("f2"));
            obtainProcessParData.CatToSepa_RtUp_Up_Std = double.Parse(nud_51_1.Value.ToString("f2"));
            obtainProcessParData.CatToSepa_RtUp_Up_Max = double.Parse(nud_51_2.Value.ToString("f2"));
            obtainProcessParData.CatToSepa_RtUp_Up_Min = double.Parse(nud_51_3.Value.ToString("f2"));
            obtainProcessParData.CatToSepa_RtUp_Rt_Std = double.Parse(nud_52_1.Value.ToString("f2"));
            obtainProcessParData.CatToSepa_RtUp_Rt_Max = double.Parse(nud_52_2.Value.ToString("f2"));
            obtainProcessParData.CatToSepa_RtUp_Rt_Min = double.Parse(nud_52_3.Value.ToString("f2"));
            obtainProcessParData.CatToSepa_LtDo_Do_Std = double.Parse(nud_53_1.Value.ToString("f2"));
            obtainProcessParData.CatToSepa_LtDo_Do_Max = double.Parse(nud_53_2.Value.ToString("f2"));
            obtainProcessParData.CatToSepa_LtDo_Do_Min = double.Parse(nud_53_3.Value.ToString("f2"));
            obtainProcessParData.CatToSepa_LtDo_Lt_Std = double.Parse(nud_54_1.Value.ToString("f2"));
            obtainProcessParData.CatToSepa_LtDo_Lt_Max = double.Parse(nud_54_2.Value.ToString("f2"));
            obtainProcessParData.CatToSepa_LtDo_Lt_Min = double.Parse(nud_54_3.Value.ToString("f2"));
            obtainProcessParData.CatToSepa_RtDo_Do_Std = double.Parse(nud_55_1.Value.ToString("f2"));
            obtainProcessParData.CatToSepa_RtDo_Do_Max = double.Parse(nud_55_2.Value.ToString("f2"));
            obtainProcessParData.CatToSepa_RtDo_Do_Min = double.Parse(nud_55_3.Value.ToString("f2"));
            obtainProcessParData.CatToSepa_RtDo_Rt_Std = double.Parse(nud_56_1.Value.ToString("f2"));
            obtainProcessParData.CatToSepa_RtDo_Rt_Max = double.Parse(nud_56_2.Value.ToString("f2"));
            obtainProcessParData.CatToSepa_RtDo_Rt_Min = double.Parse(nud_56_3.Value.ToString("f2"));

            string ObtainProcessParPath = Application.StartupPath + "\\SysConfig\\MesParam\\ObtainProcessParData.ini";
            if (obtainProcessParData.SaveIni(ObtainProcessParPath, "ObtainProcessParData"))
                MessageBox.Show("参数应用保存成功！");
            else
                MessageBox.Show("参数应用保存失败！");
        }
    }
}
