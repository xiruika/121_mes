using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataSet
{
    public class ParamSet_Mes
    {
        public class MesDataKit : TransferDataKit
        {
            public string EquipID;              //设备编号
            public string Operator;             //操作员
            public string OrderCode;            //工单代码
            public string ElecID;               //极片ID
            public string Polarity;             //极片极性
        }

        public class DiecuttingDataKit : MesDataKit
        {
            public string ProductTime;          //生产时间
            public string FeedingTime;          //上卷时间
            public string CoilCode;             //极卷卷号
            public string ElecCutterCode;       //裁断模具编号
            public string TabCutterCode;        //极耳裁切模具编号
            public string PolarityResult;       //极性判定
            public string CoilTension;          //极卷张力(N)
            public string CutterNum;            //切刀次数
            public string ElecCutterNum;        //裁断模具次数
            public string TabCutterNum;         //极耳裁切模具次数
            public string ElecHeadWidth;        //极片头宽
            public string ElecTailWidth;        //极片尾宽
            public string ElecLeftHeight;       //极片左高
            public string ElecRightHeight;      //极片右高
            public string TabHeadWidth;         //极耳头宽
            public string TabTailWidth;         //极耳尾宽
            public string TabHeight;            //极耳高度
            public string LongShoulder;         //极耳长肩宽
            public string ShortShoulder;        //极耳短肩宽
            public string SizeResult;           //尺寸判定
            public string DefectResult;         //缺陷内容
            public string FrontCoatHeight;      //极耳正面带料高度
            public string BackCoatHeight;       //极耳反面带料高度
            public string FrontDustSpeed;       //正面除尘风速(m/s)
            public string FrontIonicVoltage;    //正面离子风电压(V)
            public string BackDustSpeed;        //反面除尘风速(m/s)
            public string BackIonicVoltage;     //反面离子风电压(V)

            public override string GetFullPath()
            {
                DateTime dateTime = DateTime.Now;
                string DateStr = dateTime.ToString("yyyy-MM-dd");
                if (PublicVar.Instance.Enable_AppendPrefixForDateFolder)
                    DateStr = $"{PublicVar.Instance.MachineNo}_{PublicVar.Instance.AppName}_{PublicVar.Instance.DataDir}_{DateStr}";

                string station = Polarity == "正极" ? "B" : "A";
                return PublicVar.Instance.GetRootPath() +
                       $"{PublicVar.Instance.DataDir}\\{DateStr}\\" +
                       $"模切数据\\{PublicVar.Instance.MachineNo}_" +
                       $"{station}_{dateTime:yyyyMMdd}_{CoilCode}";
            }

            public override string[] GetHeadTitle()
            {
                return new string[] { "设备编号", "生产时间", "操作员", "工单代码", "极片ID", "极片极性", "上卷时间", "极卷卷号", "裁断模具编号", "极耳裁切模具编号", 
                                      "极性判定", "极卷张力(N)", "切刀次数", "裁断模具次数", "极耳裁切模具次数", "极片头宽", "极片尾宽", 
                                      "极片左高", "极片右高", "极耳头宽", "极耳尾宽", "极耳高度", "极耳长肩宽", "极耳短肩宽",
                                      "尺寸判定", "缺陷内容", "极耳正面带料高度", "极耳反面带料高度", "正面除尘风速(m/s)", "正面离子风电压(V)",
                                      "反面除尘风速(m/s)", "反面离子风电压(V)" };
            }

            public override string[] GetValue()
            {
                return new string[] { EquipID, ProductTime, Operator, OrderCode, ElecID, Polarity, FeedingTime, CoilCode, ElecCutterCode, TabCutterCode, 
                                      PolarityResult, CoilTension, CutterNum, ElecCutterNum, TabCutterNum, ElecHeadWidth, ElecTailWidth,
                                      ElecLeftHeight, ElecRightHeight, TabHeadWidth, TabTailWidth, TabHeight, LongShoulder, ShortShoulder,
                                      SizeResult, DefectResult, FrontCoatHeight, BackCoatHeight, FrontDustSpeed, FrontIonicVoltage,
                                      BackDustSpeed, BackIonicVoltage };
            }

            public override void SetValue(params string[] value)
            {
                try
                {
                    if (value.Length >= 32)
                    {
                        EquipID = value[0];
                        ProductTime = value[1];
                        Operator = value[2];
                        OrderCode = value[3];
                        FeedingTime = value[4];
                        CoilCode = value[5];
                        ElecCutterCode = value[6];
                        TabCutterCode = value[7];
                        PolarityResult = value[8] == "1" ? "OK" : "NG";
                        CoilTension = (int.Parse(value[9]) / 100.0).ToString("f2");
                        CutterNum = value[10];
                        ElecCutterNum = value[11];
                        TabCutterNum = value[12];
                        ElecHeadWidth = (int.Parse(value[13]) / 100.0).ToString("f2");
                        ElecTailWidth = (int.Parse(value[14]) / 100.0).ToString("f2");
                        ElecLeftHeight = (int.Parse(value[15]) / 100.0).ToString("f2");
                        ElecRightHeight = (int.Parse(value[16]) / 100.0).ToString("f2");
                        TabHeadWidth = (int.Parse(value[17]) / 100.0).ToString("f2");
                        TabTailWidth = (int.Parse(value[18]) / 100.0).ToString("f2");
                        TabHeight = (int.Parse(value[19]) / 100.0).ToString("f2");
                        LongShoulder = (int.Parse(value[20]) / 100.0).ToString("f2");
                        ShortShoulder = (int.Parse(value[21]) / 100.0).ToString("f2");
                        SizeResult = value[22] == "1" ? "OK" : "NG";
                        DefectResult = NGReason_Defect.GetReasonDesc(int.Parse(value[23]));
                        FrontCoatHeight = (int.Parse(value[24]) / 100.0).ToString("f2");
                        BackCoatHeight = (int.Parse(value[25]) / 100.0).ToString("f2");
                        FrontDustSpeed = (int.Parse(value[26]) / 100.0).ToString("f2");
                        FrontIonicVoltage = (int.Parse(value[27]) / 100.0).ToString("f2");
                        BackDustSpeed = (int.Parse(value[28]) / 100.0).ToString("f2");
                        BackIonicVoltage = (int.Parse(value[29]) / 100.0).ToString("f2");
                        ElecID = value[30];
                        Polarity = value[31] == "1" ? "正极" : "负极";
                    }
                }
                catch { }
            }
        }

        public class LaminationDataKit : MesDataKit
        {
            public string ProductTime;              //生产时间
            public string BatteryCode;              //裸电芯条码
            public string AnoCoilCode;              //正极极卷卷号
            public string CatCoilCode;              //负极极卷卷号
            public string SepaCoilCode;             //隔膜卷号
            public string BlueTapeCode1;            //蓝胶1卷号
            public string BlueTapeCode2;            //蓝胶2卷号
            public string CutterPressure;           //叠片台压刀压力(MPa)
            public string SepaTension;              //隔膜张力(N)
            public string EquipNumber;              //叠片台号
            public string Station;                  //叠片工位
            public string ElecTier;                 //叠片层数
            public string CatTier;                  //负极层数
            public string AnoTier;                  //正极层数

            public string AnoToCat_LeftUp_U;        //正/负极Og(左上角-上间距)
            public string AnoToCat_LeftUp_L;        //正/负极Og(左上角-左间距)
            public string AnoToCat_RightUp_U;       //正/负极Og(右上角-上间距)
            public string AnoToCat_RightUp_R;       //正/负极Og(右上角-右间距)
            public string AnoToCat_LeftDo_D;        //正/负极Og(左下角-下间距)
            public string AnoToCat_LeftDo_L;        //正/负极Og(左下角-左间距)
            public string AnoToCat_RightDo_D;       //正/负极Og(右下角-下间距)
            public string AnoToCat_RightDo_R;       //正/负极Og(右下角-右间距)

            public string CatToSepa_LeftUp_U;       //负/隔膜Og(左上角-上间距)
            public string CatToSepa_LeftUp_L;       //负/隔膜Og(左上角-左间距)
            public string CatToSepa_RightUp_U;      //负/隔膜Og(右上角-上间距)
            public string CatToSepa_RightUp_R;      //负/隔膜Og(右上角-右间距)
            public string CatToSepa_LeftDo_D;       //负/隔膜Og(左下角-下间距)
            public string CatToSepa_LeftDo_L;       //负/隔膜Og(左下角-左间距)
            public string CatToSepa_RightDo_D;      //负/隔膜Og(右下角-下间距)
            public string CatToSepa_RightDo_R;      //负/隔膜Og(右下角-右间距)

            public string AdjacentElec_LeftUp_U;    //相邻同极性Og(左上角-上间距)
            public string AdjacentElec_LeftUp_L;    //相邻同极性Og(左上角-左间距)
            public string AdjacentElec_RightUp_U;   //相邻同极性Og(右上角-上间距)
            public string AdjacentElec_RightUp_R;   //相邻同极性Og(右上角-右间距)
            public string AdjacentElec_LeftDo_D;    //相邻同极性Og(左下角-下间距)
            public string AdjacentElec_LeftDo_L;    //相邻同极性Og(左下角-左间距)
            public string AdjacentElec_RightDo_D;   //相邻同极性Og(右下角-下间距)
            public string AdjacentElec_RightDo_R;   //相邻同极性Og(右下角-右间距)

            public string DustSpeed;                //叠片台除尘风速(m/s)
            public string IonicVoltage;             //离子风电压(V)
            public string SepaCutterLife;           //叠片工位隔膜切刀寿命
            public string CutterLife_1;             //叠片工位1#压刀寿命
            public string CutterLife_2;             //叠片工位2#压刀寿命
            public string CutterLife_3;             //叠片工位3#压刀寿命
            public string CutterLife_4;             //叠片工位4#压刀寿命
            public string TapeCutterLife;           //二维码胶纸切刀寿命

            public string CurTierAlignResult;       //单层对齐度结果
            public string BatteryAlignResult;       //电芯对齐度结果

            public string PolarityResult;           //极性判定
            public string CoilTension;              //极卷张力(N)
            public string FeedLength;               //送料长度
            public string CutterNum;                //切刀次数
            public string ElecHeadWidth;            //极片头宽
            public string ElecTailWidth;            //极片尾宽
            public string ElecLeftHeight;           //极片左高
            public string ElecRightHeight;          //极片右高
            public string TabHeadWidth;             //极耳头宽
            public string TabTailWidth;             //极耳尾宽
            public string TabHeight;                //极耳高度
            public string LongShoulder;             //极耳长肩宽
            public string ShortShoulder;            //极耳短肩宽
            public string SizeResult;               //尺寸判定
            public string DefectResult;             //缺陷内容
            public string FrontCoatHeight;          //极耳正面带料高度
            public string BackCoatHeight;           //极耳反面带料高度
            public string FrontDustSpeed;           //正面除尘风速(m/s)
            public string FrontIonicVoltage;        //正面离子风电压(V)
            public string BackDustSpeed;            //反面除尘风速(m/s)
            public string BackIonicVoltage;         //反面离子风电压(V)

            public override string GetFullPath()
            {
                return PublicVar.Instance.GetRootPath() +
                       $"{PublicVar.Instance.TempDataDir}\\" +
                       $"{BatteryCode}";
            }

            public override string[] GetHeadTitle()
            {
                return new string[] { "设备编号", "生产时间", "操作员", "工单代码", "极片ID", "极片极性", "裸电芯条码",  
                                      "正极极卷卷号", "负极极卷卷号", "隔膜卷号", "蓝胶1卷号", "蓝胶2卷号",
                                      "隔膜张力(N)", "叠片台号", "叠片工位", "叠片层数", "负极层数", "正极层数",

                                      "正/负极Og(左上角-上间距)", "正/负极Og(左上角-左间距)",
                                      "正/负极Og(右上角-上间距)", "正/负极Og(右上角-右间距)",
                                      "正/负极Og(左下角-下间距)", "正/负极Og(左下角-左间距)",
                                      "正/负极Og(右下角-下间距)", "正/负极Og(右下角-右间距)",

                                      "负/隔膜Og(左上角-上间距)", "负/隔膜Og(左上角-左间距)",
                                      "负/隔膜Og(右上角-上间距)", "负/隔膜Og(右上角-右间距)",
                                      "负/隔膜Og(左下角-下间距)", "负/隔膜Og(左下角-左间距)",
                                      "负/隔膜Og(右下角-下间距)", "负/隔膜Og(右下角-右间距)",

                                      "相邻同极性Og(左上角-上间距)", "相邻同极性Og(左上角-左间距)",
                                      "相邻同极性Og(右上角-上间距)", "相邻同极性Og(右上角-右间距)",
                                      "相邻同极性Og(左下角-下间距)", "相邻同极性Og(左下角-左间距)",
                                      "相邻同极性Og(右下角-下间距)", "相邻同极性Og(右下角-右间距)",

                                      "叠片台除尘风速(m/s)", "离子风电压(V)", "叠片工位隔膜切刀寿命",
                                      "叠片工位1#压刀寿命", "叠片工位2#压刀寿命", "叠片工位3#压刀寿命", 
                                      "叠片工位4#压刀寿命", "二维码胶纸切刀寿命",

                                      "单层对齐度结果", "电芯对齐度结果",

                                      "极性判定", "极卷张力(N)", "送料长度", "切刀次数", 
                                      "极片头宽", "极片尾宽", "极片左高", "极片右高", 
                                      "极耳头宽", "极耳尾宽", "极耳高度", "极耳长肩宽", "极耳短肩宽",
                                      "尺寸判定", "缺陷内容", "极耳正面带料高度", "极耳反面带料高度", 
                                      "正面除尘风速(m/s)", "正面离子风电压(V)",
                                      "反面除尘风速(m/s)", "反面离子风电压(V)" };
            }

            public override string[] GetValue()
            {
                return new string[] { EquipID, ProductTime, Operator, OrderCode, ElecID, Polarity, BatteryCode, 
                                      AnoCoilCode, CatCoilCode, SepaCoilCode, BlueTapeCode1, BlueTapeCode2,
                                      SepaTension, EquipNumber, Station, ElecTier, CatTier, AnoTier,

                                      AnoToCat_LeftUp_U, AnoToCat_LeftUp_L,
                                      AnoToCat_RightUp_U, AnoToCat_RightUp_R,
                                      AnoToCat_LeftDo_D, AnoToCat_LeftDo_L,
                                      AnoToCat_RightDo_D, AnoToCat_RightDo_R,

                                      CatToSepa_LeftUp_U, CatToSepa_LeftUp_L,
                                      CatToSepa_RightUp_U, CatToSepa_RightUp_R,
                                      CatToSepa_LeftDo_D, CatToSepa_LeftDo_L,
                                      CatToSepa_RightDo_D, CatToSepa_RightDo_R,

                                      AdjacentElec_LeftUp_U, AdjacentElec_LeftUp_L,
                                      AdjacentElec_RightUp_U, AdjacentElec_RightUp_R,
                                      AdjacentElec_LeftDo_D, AdjacentElec_LeftDo_L,
                                      AdjacentElec_RightDo_D, AdjacentElec_RightDo_R,

                                      DustSpeed, IonicVoltage, SepaCutterLife,
                                      CutterLife_1, CutterLife_2, CutterLife_3, 
                                      CutterLife_4, TapeCutterLife,

                                      CurTierAlignResult, BatteryAlignResult,

                                      PolarityResult, CoilTension, FeedLength, CutterNum, 
                                      ElecHeadWidth, ElecTailWidth, ElecLeftHeight, ElecRightHeight, 
                                      TabHeadWidth, TabTailWidth, TabHeight, LongShoulder, ShortShoulder,
                                      SizeResult, DefectResult, FrontCoatHeight, BackCoatHeight, 
                                      FrontDustSpeed, FrontIonicVoltage,
                                      BackDustSpeed, BackIonicVoltage };
            }

            public override void SetValue(params string[] value)
            {
                try
                {
                    if (value.Length >= 43)
                    {
                        EquipID = value[0];
                        ProductTime = value[1];
                        Operator = value[2];
                        OrderCode = value[3];
                        BatteryCode = value[4];
                        AnoCoilCode = value[5];
                        CatCoilCode = value[6];
                        SepaCoilCode = value[7];
                        BlueTapeCode1 = value[8];
                        BlueTapeCode2 = value[9];
                        CutterPressure = (int.Parse(value[10]) / 100.0).ToString("f2");
                        SepaTension = (int.Parse(value[11]) / 100.0).ToString("f2");
                        EquipNumber = value[12] + "#";

                        if (value[13] == "1") Station = "C";
                        else if (value[13] == "2") Station = "D";
                        else Station = "E";

                        ElecTier = value[14];

                        AnoToCat_LeftUp_U = (int.Parse(value[18]) / 100.0).ToString("f2");
                        AnoToCat_LeftUp_L = (int.Parse(value[17]) / 100.0).ToString("f2");
                        AnoToCat_RightUp_U = (int.Parse(value[20]) / 100.0).ToString("f2");
                        AnoToCat_RightUp_R = (int.Parse(value[19]) / 100.0).ToString("f2");
                        AnoToCat_LeftDo_D = (int.Parse(value[16]) / 100.0).ToString("f2");
                        AnoToCat_LeftDo_L = (int.Parse(value[15]) / 100.0).ToString("f2");
                        AnoToCat_RightDo_D = (int.Parse(value[22]) / 100.0).ToString("f2");
                        AnoToCat_RightDo_R = (int.Parse(value[21]) / 100.0).ToString("f2");

                        //AnoToCat_LeftUp_U = (int.Parse(value[22]) / 100.0).ToString("f2");
                        //AnoToCat_LeftUp_L = (int.Parse(value[21]) / 100.0).ToString("f2");
                        //AnoToCat_RightUp_U = (int.Parse(value[16]) / 100.0).ToString("f2");
                        //AnoToCat_RightUp_R = (int.Parse(value[15]) / 100.0).ToString("f2");
                        //AnoToCat_LeftDo_D = (int.Parse(value[20]) / 100.0).ToString("f2");
                        //AnoToCat_LeftDo_L = (int.Parse(value[19]) / 100.0).ToString("f2");
                        //AnoToCat_RightDo_D = (int.Parse(value[18]) / 100.0).ToString("f2");
                        //AnoToCat_RightDo_R = (int.Parse(value[17]) / 100.0).ToString("f2");

                        if (value[40] == "1")
                        {
                            CatToSepa_LeftUp_U = "/";
                            CatToSepa_LeftUp_L = "/";
                            CatToSepa_RightUp_U = "/";
                            CatToSepa_RightUp_R = "/";
                            CatToSepa_LeftDo_D = "/";
                            CatToSepa_LeftDo_L = "/";
                            CatToSepa_RightDo_D = "/";
                            CatToSepa_RightDo_R = "/";
                        }
                        else
                        {
                            CatToSepa_LeftUp_U = (int.Parse(value[26]) / 100.0).ToString("f2");
                            CatToSepa_LeftUp_L = (int.Parse(value[25]) / 100.0).ToString("f2");
                            CatToSepa_RightUp_U = (int.Parse(value[28]) / 100.0).ToString("f2");
                            CatToSepa_RightUp_R = (int.Parse(value[27]) / 100.0).ToString("f2");
                            CatToSepa_LeftDo_D = (int.Parse(value[24]) / 100.0).ToString("f2");
                            CatToSepa_LeftDo_L = (int.Parse(value[23]) / 100.0).ToString("f2");
                            CatToSepa_RightDo_D = (int.Parse(value[30]) / 100.0).ToString("f2");
                            CatToSepa_RightDo_R = (int.Parse(value[29]) / 100.0).ToString("f2");

                            //CatToSepa_LeftUp_U = (int.Parse(value[30]) / 100.0).ToString("f2");
                            //CatToSepa_LeftUp_L = (int.Parse(value[29]) / 100.0).ToString("f2");
                            //CatToSepa_RightUp_U = (int.Parse(value[24]) / 100.0).ToString("f2");
                            //CatToSepa_RightUp_R = (int.Parse(value[23]) / 100.0).ToString("f2");
                            //CatToSepa_LeftDo_D = (int.Parse(value[28]) / 100.0).ToString("f2");
                            //CatToSepa_LeftDo_L = (int.Parse(value[27]) / 100.0).ToString("f2");
                            //CatToSepa_RightDo_D = (int.Parse(value[26]) / 100.0).ToString("f2");
                            //CatToSepa_RightDo_R = (int.Parse(value[25]) / 100.0).ToString("f2");
                        }

                        if (value.Length >= 51)
                        {
                            AdjacentElec_LeftUp_U = (int.Parse(value[46]) / 100.0).ToString("f2");
                            AdjacentElec_LeftUp_L = (int.Parse(value[45]) / 100.0).ToString("f2");
                            AdjacentElec_RightUp_U = (int.Parse(value[48]) / 100.0).ToString("f2");
                            AdjacentElec_RightUp_R = (int.Parse(value[47]) / 100.0).ToString("f2");
                            AdjacentElec_LeftDo_D = (int.Parse(value[44]) / 100.0).ToString("f2");
                            AdjacentElec_LeftDo_L = (int.Parse(value[43]) / 100.0).ToString("f2");
                            AdjacentElec_RightDo_D = (int.Parse(value[50]) / 100.0).ToString("f2");
                            AdjacentElec_RightDo_R = (int.Parse(value[49]) / 100.0).ToString("f2");

                            //AdjacentElec_LeftUp_U = (int.Parse(value[50]) / 100.0).ToString("f2");
                            //AdjacentElec_LeftUp_L = (int.Parse(value[49]) / 100.0).ToString("f2");
                            //AdjacentElec_RightUp_U = (int.Parse(value[44]) / 100.0).ToString("f2");
                            //AdjacentElec_RightUp_R = (int.Parse(value[43]) / 100.0).ToString("f2");
                            //AdjacentElec_LeftDo_D = (int.Parse(value[48]) / 100.0).ToString("f2");
                            //AdjacentElec_LeftDo_L = (int.Parse(value[47]) / 100.0).ToString("f2");
                            //AdjacentElec_RightDo_D = (int.Parse(value[46]) / 100.0).ToString("f2");
                            //AdjacentElec_RightDo_R = (int.Parse(value[45]) / 100.0).ToString("f2");
                        }

                        DustSpeed = (int.Parse(value[31]) / 100.0).ToString("f2");
                        IonicVoltage = (int.Parse(value[32]) / 100.0).ToString("f2");
                        SepaCutterLife = value[33];
                        CutterLife_1 = value[34];
                        CutterLife_2 = value[35];
                        CutterLife_3 = value[36];
                        CutterLife_4 = value[37];
                        TapeCutterLife = value[38];
                        ElecID = value[39];
                        Polarity = value[40] == "1" ? "正极" : "负极";

                        CurTierAlignResult = value[41] == "0" ? "OK" : "NG";
                        BatteryAlignResult = value[42] == "0" ? "OK" : "NG";

                        if (value.Length >= 72)
                        {
                            PolarityResult = value[51] == "1" ? "OK" : "NG";
                            CoilTension = (int.Parse(value[52]) / 100.0).ToString("f2");
                            FeedLength = (int.Parse(value[53]) / 100.0).ToString("f2");
                            CutterNum = value[54];
                            FrontCoatHeight = (int.Parse(value[55]) / 100.0).ToString("f2");
                            BackCoatHeight = (int.Parse(value[56]) / 100.0).ToString("f2");
                            ElecHeadWidth = (int.Parse(value[57]) / 100.0).ToString("f2");
                            ElecTailWidth = (int.Parse(value[58]) / 100.0).ToString("f2");
                            ElecLeftHeight = (int.Parse(value[59]) / 100.0).ToString("f2");
                            ElecRightHeight = (int.Parse(value[60]) / 100.0).ToString("f2");
                            TabHeadWidth = (int.Parse(value[61]) / 100.0).ToString("f2");
                            TabTailWidth = (int.Parse(value[62]) / 100.0).ToString("f2");
                            TabHeight = (int.Parse(value[63]) / 100.0).ToString("f2");
                            LongShoulder = (int.Parse(value[64]) / 100.0).ToString("f2");
                            ShortShoulder = (int.Parse(value[65]) / 100.0).ToString("f2");
                            SizeResult = value[66] == "1" ? "OK" : "NG";
                            DefectResult = NGReason_Defect.GetReasonDesc(int.Parse(value[67]));
                            FrontDustSpeed = (int.Parse(value[68]) / 100.0).ToString("f2");
                            FrontIonicVoltage = (int.Parse(value[69]) / 100.0).ToString("f2");
                            BackDustSpeed = (int.Parse(value[70]) / 100.0).ToString("f2");
                            BackIonicVoltage = (int.Parse(value[71]) / 100.0).ToString("f2");
                        }

                        if (value.Length >= 74)
                        {
                            CatTier = value[72];
                            AnoTier = value[73];
                        }
                    }
                }
                catch { }
            }
        }

        public class ExcludeInfoDataKit : MesDataKit
        {
            public string CoilCode;             //极卷卷号
            public string Time;                 //踢废时间
            public string Station;              //踢废工位
            public string Reason;               //踢废原因
            public string Remark;               //备注

            public override string GetFullPath()
            {
                DateTime dateTime = DateTime.Now;
                string DateStr = dateTime.ToString("yyyy-MM-dd");
                if (PublicVar.Instance.Enable_AppendPrefixForDateFolder)
                    DateStr = $"{PublicVar.Instance.MachineNo}_{PublicVar.Instance.AppName}_{PublicVar.Instance.DataDir}_{DateStr}";

                return PublicVar.Instance.GetRootPath() +
                       $"{PublicVar.Instance.DataDir}\\{DateStr}\\" +
                       $"{PublicVar.Instance.MachineNo}_{dateTime:yyyyMMdd}_踢废数据";
            }

            public override string[] GetHeadTitle()
            {
                return new string[] { "设备编号", "操作员", "工单代码", "极片ID", "极卷卷号", "踢废时间", "极片极性", "踢废工位", "踢废原因", "备注" };
            }

            public override string[] GetValue()
            {
                return new string[] { EquipID, Operator, OrderCode, ElecID, CoilCode, Time, Polarity, Station, Reason, Remark };
            }

            public override void SetValue(params string[] value)
            {
                try
                {
                    if (value.Length >= 9)
                    {
                        EquipID = value[0];
                        Operator = value[1];
                        OrderCode = value[2];
                        CoilCode = value[3];
                        Time = value[4];
                        Polarity = value[5] == "1" ? "正极" : "负极";
                        Remark = value[7];
                        ElecID = value[8];

                        switch (value[6])
                        {
                            case "1":
                                {
                                    Station = "线扫";
                                    Reason = NGReason_Defect.GetReasonDesc(int.Parse(value[7]));
                                }
                                break;
                            case "2":
                                {
                                    Station = "尺寸";
                                    Reason = NGReason_Size.GetReasonDesc(int.Parse(value[7]));
                                }
                                break;
                            case "3":
                                {
                                    Station = "C预定位";
                                    Reason = NGReason_Rectify.GetReasonDesc(int.Parse(value[7]));
                                }
                                break;
                            case "4":
                                {
                                    Station = "C对齐度";
                                    Reason = NGReason_Align.GetReasonDesc(int.Parse(value[7]));
                                }
                                break;
                            case "5":
                                {
                                    Station = "D预定位";
                                    Reason = NGReason_Rectify.GetReasonDesc(int.Parse(value[7]));
                                }
                                break;
                            case "6":
                                {
                                    Station = "D对齐度";
                                    Reason = NGReason_Align.GetReasonDesc(int.Parse(value[7]));
                                }
                                break;
                            case "7":
                                {
                                    Station = "E预定位";
                                    Reason = NGReason_Rectify.GetReasonDesc(int.Parse(value[7]));
                                }
                                break;
                            case "8":
                                {
                                    Station = "E对齐度";
                                    Reason = NGReason_Align.GetReasonDesc(int.Parse(value[7]));
                                }
                                break;
                            default:
                                break;
                        }
                    }
                }
                catch { }
            }
        }
    }

    public class NGReason_Rectify
    {
        public const string Data_TimeOut = "接收数据超时";
        public const string VacuumWarning = "真空报警";
        public const string FindLine_Fail = "找边失败";
        public const string FindLine_FoolProof = "首检极片直角NG";
        public const string Elec_RDefect = "极片圆角NG";
        public const string Elec_Width = "极片宽度NG";
        public const string Elec_Height = "极片高度NG";
        public const string Elec_Diagonal = "极片对角线NG";
        public const string Tab_Size = "极耳尺寸NG";
        public const string Tab_Reverse = "极耳反向";
        public const string Tab_Turnover = "极耳翻折";
        public const string PutElec_OverRange = "纠偏超限";
        public const string Mark_OverRange = "Mark点超限";
        public const string Recheck_OverRange = "复检超限";
        public const string NotHaveElec = "无极片";
        public const string ElecPos_OverRange = "放片超限";
        public const string Elec_StateChange = "极片状态不稳";
        public const string Elec_FLineChange = "极片找边错位";
        public const string Elec_TwoSheet = "极片双张";
        public const string ExternalOcclusion = "外物遮挡";
        public const string Elec_Lack = "极片掉片";
        public const string Recheck_FoolProof = "复检极片直角NG";
        public const string Other = "其他异常";

        private static readonly Dictionary<string, int> NGReasonDict = new Dictionary<string, int>
        {
            { Data_TimeOut, -1 },
            { VacuumWarning, -2 },
            { FindLine_Fail, 1 },
            { FindLine_FoolProof, 2 },
            { Elec_RDefect, 3 },
            { Elec_Width, 4 },
            { Elec_Height, 5 },
            { Elec_Diagonal, 6 },
            { Tab_Size, 7 },
            { Tab_Reverse, 8 },
            { Tab_Turnover, 9 },
            { PutElec_OverRange, 10 },
            { Mark_OverRange, 11 },
            { Recheck_OverRange, 12 },
            { NotHaveElec, 13 },
            { ElecPos_OverRange, 14 },
            { Elec_StateChange, 15 },
            { Elec_FLineChange, 16 },
            { Elec_TwoSheet, 17 },
            { ExternalOcclusion, 18 },
            { Elec_Lack, 19 },
            { Recheck_FoolProof, 20 },
            { Other, 255 }
        };

        public static int GetReasonCode(string ngReason)
        {
            if (NGReasonDict.ContainsKey(ngReason))
                return NGReasonDict[ngReason];
            else
                return 0;
        }

        public static string GetReasonCodeHex(string ngReason)
        {
            if (NGReasonDict.ContainsKey(ngReason))
                return "N" + NGReasonDict[ngReason].ToString("X2");
            else
                return "-";
        }

        public static string GetReasonDesc(int ngReason)
        {
            if (NGReasonDict.ContainsValue(ngReason))
                return NGReasonDict.Where(x => x.Value == ngReason).ToArray()[0].Key;
            else
                return "-";
        }
    }

    public class NGReason_Align
    {
        public const string Data_TimeOut = "接收数据超时";
        public const string VacuumWarning = "真空报警";
        public const string ElecOffset_X = "极片角点X偏移超限";
        public const string ElecOffset_Y = "极片角点Y偏移超限";
        public const string SepaOffset_X = "隔膜角点X偏移超限";
        public const string SepaOffset_Y = "隔膜角点Y偏移超限";
        public const string WhiteOffset = "白边角点偏移超限";
        public const string ElecToSepa_X = "隔膜到极片间距X NG";
        public const string ElecToSepa_Y = "隔膜到极片间距Y NG";
        public const string ElecToElec_X = "极片到极片间距X NG";
        public const string ElecToElec_Y = "极片到极片间距Y NG";
        public const string WhiteToSepa = "隔膜到白边间距 NG";
        public const string OverallElec_X = "极片X方向整体对齐度NG";
        public const string OverallElec_Y = "极片Y方向整体对齐度NG";
        public const string OverallSepa_X = "隔膜X方向整体对齐度NG";
        public const string OverallSepa_Y = "隔膜Y方向整体对齐度NG";
        public const string FindLine_FoolProof = "极片直角NG";
        public const string Elec_Width = "极片宽度NG";
        public const string Elec_Height = "极片高度NG";
        public const string Elec_Turnover = "极片翻折";
        public const string Mark_OverRange = "Mark点超限";
        public const string NotHaveElec = "无极片";
        public const string Elec_Lack = "极片掉片";
        public const string Elec_TwoSheet = "极片双张";
        public const string AdjacentElec_X = "相邻同极性间距X NG";
        public const string AdjacentElec_Y = "相邻同极性间距Y NG";
        public const string Other = "其他异常";

        private static readonly Dictionary<string, int> NGReasonDict = new Dictionary<string, int>
        {
            { Data_TimeOut, -1 },
            { VacuumWarning, -2 },
            { ElecOffset_X, 1 },
            { ElecOffset_Y, 2 },
            { SepaOffset_X, 3 },
            { SepaOffset_Y, 4 },
            { WhiteOffset, 5 },
            { ElecToSepa_X, 6 },
            { ElecToSepa_Y, 7 },
            { ElecToElec_X, 8 },
            { ElecToElec_Y, 9 },
            { WhiteToSepa, 10 },
            { OverallElec_X, 11 },
            { OverallElec_Y, 12 },
            { OverallSepa_X, 13 },
            { OverallSepa_Y, 14 },
            { FindLine_FoolProof, 15 },
            { Elec_Width, 16 },
            { Elec_Height, 17 },
            { Elec_Turnover, 18 },
            { Mark_OverRange, 19 },
            { NotHaveElec, 20 },
            { Elec_Lack, 21 },
            { Elec_TwoSheet, 22 },
            { AdjacentElec_X, 23 },
            { AdjacentElec_Y, 24 },
            { Other, 255 }
        };

        public static int GetReasonCode(string ngReason)
        {
            if (NGReasonDict.ContainsKey(ngReason))
                return NGReasonDict[ngReason];
            else
                return 0;
        }

        public static string GetReasonCodeHex(string ngReason)
        {
            if (NGReasonDict.ContainsKey(ngReason))
                return "N" + NGReasonDict[ngReason].ToString("X2");
            else
                return "-";
        }

        public static string GetReasonDesc(int ngReason)
        {
            if (NGReasonDict.ContainsValue(ngReason))
                return NGReasonDict.Where(x => x.Value == ngReason).ToArray()[0].Key;
            else
                return "-";
        }
    }

    public class NGReason_Defect
    {
        public const string Data_TimeOut = "接收数据超时";
        public const string VacuumWarning = "真空报警";
        public const string Elec_FindLine_Fail = "极片找边失败";
        public const string WaitMaterial_FindLine_Fail = "带料找边失败";
        public const string White_FindLine_Fail = "白边找边失败";
        public const string Elec_Tape = "极片胶带";
        public const string Elec_Bright = "单面涂布或粘辊";
        public const string Elec_Dark = "未辊压";
        public const string Elec_Foil = "露箔";
        public const string Elec_Hole = "破损";
        public const string Edge_Foil = "边缘掉粉";
        public const string Edge_Crack = "边缘裂纹";
        public const string H_Scratch = "横向划痕";
        public const string V_Scratch = "竖向划痕";
        public const string WhiteSpot = "白斑或突出";
        public const string BlackSpot = "黑斑或气泡";
        public const string CoatDefect = "带料缺陷";
        public const string WhiteDefect = "白边缺陷";
        public const string Coat_Size = "带料高度";
        public const string WhiteWidth_Size = "白边宽度";
        public const string HeadWidth_Size = "极片头宽";
        public const string TailWidth_Size = "极片尾宽";
        public const string DownHeight_Size = "极片下高";
        public const string UpHeight_Size = "极片上高";
        public const string Tab_Marking = "极耳喷码";
        public const string Tab_NotCut = "极耳未裁断";
        public const string NotHaveElec = "无极片";
        public const string Elec_Lack = "极片缺片";
        public const string Elec_Deviate = "极片跑偏";
        public const string Elec_Crumb = "碎屑或掉粉";
        public const string UpInspectNG = "上线扫检测NG";
        public const string SizeInspectNG = "尺寸检测NG";
        public const string Elec_Splice = "极片接带";
        public const string Other = "其他异常";

        private static readonly Dictionary<string, int> NGReasonDict = new Dictionary<string, int>
        {
            { Data_TimeOut, -1 },
            { VacuumWarning, -2 },
            { Elec_FindLine_Fail, 1 },
            { WaitMaterial_FindLine_Fail, 2 },
            { White_FindLine_Fail, 3 },
            { Elec_Tape, 4 },
            { Elec_Bright, 5 },
            { Elec_Dark, 6 },
            { Elec_Foil, 7 },
            { Elec_Hole, 8 },
            { Edge_Foil, 9 },
            { Edge_Crack, 10 },
            { H_Scratch, 11 },
            { V_Scratch, 12 },
            { WhiteSpot, 13 },
            { BlackSpot, 14 },
            { CoatDefect, 15 },
            { WhiteDefect, 16 },
            { Coat_Size, 17 },
            { WhiteWidth_Size, 18 },
            { HeadWidth_Size, 19 },
            { TailWidth_Size, 20 },
            { DownHeight_Size, 21 },
            { UpHeight_Size, 22 },
            { Tab_Marking, 23 },
            { Tab_NotCut, 24 },
            { NotHaveElec, 25 },
            { Elec_Lack, 26 },
            { Elec_Deviate, 27 },
            { Elec_Crumb, 28 },
            { UpInspectNG, 29 },
            { SizeInspectNG, 30 },
            { Elec_Splice, 31 },
            { Other, 255 }
        };

        public static int GetReasonCode(string ngReason)
        {
            if (NGReasonDict.ContainsKey(ngReason))
                return NGReasonDict[ngReason];
            else
                return 0;
        }

        public static string GetReasonCodeHex(string ngReason)
        {
            if (NGReasonDict.ContainsKey(ngReason))
                return "N" + NGReasonDict[ngReason].ToString("X2");
            else
                return "-";
        }

        public static string GetReasonDesc(int ngReason)
        {
            if (NGReasonDict.ContainsValue(ngReason))
                return NGReasonDict.Where(x => x.Value == ngReason).ToArray()[0].Key;
            else
                return "-";
        }
    }

    public class NGReason_Size
    {
        public const string Data_TimeOut = "接收数据超时";
        public const string VacuumWarning = "真空报警";
        public const string Tab_Fold = "极耳翻折";
        public const string Elec_RDefect = "极片圆角";
        public const string Elec_VDefect = "极片V角";
        public const string Elec_Angle = "极片直角";
        public const string Elec_Width = "极片宽度";
        public const string Elec_Height = "极片高度";
        public const string Elec_Coat = "涂布高度";
        public const string Elec_Diagonal = "极片对角";
        public const string Elec_White = "陶瓷边宽";
        public const string Tab_Width = "极耳宽度";
        public const string Tab_Height = "极耳高度";
        public const string Tab_Coat = "极耳带料";
        public const string Tab_Shoulder = "极耳肩宽";
        public const string NotHaveElec = "无极片";
        public const string FindLineFail = "找边失败";
        public const string Elec_Deviate = "极片跑偏";
        public const string Elec_Chipping = "极片异物";
        public const string Elec_Lack = "极片缺片";
        public const string Elec_Splice = "极片接带";
        public const string Other = "其他异常";

        private static readonly Dictionary<string, int> NGReasonDict = new Dictionary<string, int>
        {
            { Data_TimeOut, -1 },
            { VacuumWarning, -2 },
            { Tab_Fold, 1 },
            { Elec_RDefect, 2 },
            { Elec_VDefect, 3 },
            { Elec_Angle, 4 },
            { Elec_Width, 5 },
            { Elec_Height, 6 },
            { Elec_Coat, 7 },
            { Elec_Diagonal, 8 },
            { Elec_White, 9 },
            { Tab_Width, 10 },
            { Tab_Height, 11 },
            { Tab_Coat, 12 },
            { Tab_Shoulder, 13 },
            { NotHaveElec, 14 },
            { FindLineFail, 15 },
            { Elec_Deviate, 16 },
            { Elec_Chipping, 17 },
            { Elec_Lack, 18 },
            { Elec_Splice, 19 },
            { Other, 255 }
        };

        public static int GetReasonCode(string ngReason)
        {
            if (NGReasonDict.ContainsKey(ngReason))
                return NGReasonDict[ngReason];
            else
                return 0;
        }

        public static string GetReasonCodeHex(string ngReason)
        {
            if (NGReasonDict.ContainsKey(ngReason))
                return "N" + NGReasonDict[ngReason].ToString("X2");
            else
                return "-";
        }

        public static string GetReasonDesc(int ngReason)
        {
            if (NGReasonDict.ContainsValue(ngReason))
                return NGReasonDict.Where(x => x.Value == ngReason).ToArray()[0].Key;
            else
                return "-";
        }
    }

    public class NGReason_Tab
    {
        public const string Data_TimeOut = "接收数据超时";
        public const string VacuumWarning = "真空报警";
        public const string Coil_OffTracking = "料带跑偏";
        public const string FindLine_FoolProof = "找边角度超限";
        public const string NotHaveTab = "无极耳";
        public const string Coil_Tapebreak = "料带断带";


        private static readonly Dictionary<string, int> NGReasonDict = new Dictionary<string, int>
        {
            { Data_TimeOut, -1 },
            { VacuumWarning, -2 },
            { Coil_OffTracking, 1 },
            { FindLine_FoolProof, 2 },
            { NotHaveTab, 3 },
            { Coil_Tapebreak, 4 }
        };

        public static int GetReasonCode(string ngReason)
        {
            if (NGReasonDict.ContainsKey(ngReason))
                return NGReasonDict[ngReason];
            else
                return 0;
        }

        public static string GetReasonCodeHex(string ngReason)
        {
            if (NGReasonDict.ContainsKey(ngReason))
                return "N" + NGReasonDict[ngReason].ToString("X2");
            else
                return "-";
        }

        public static string GetReasonDesc(int ngReason)
        {
            if (NGReasonDict.ContainsValue(ngReason))
                return NGReasonDict.Where(x => x.Value == ngReason).ToArray()[0].Key;
            else
                return "-";
        }
    }

    public class NGReason_Battery
    {
        public const string BatteryAlignNG_C = "C工位电芯对齐度NG";
        public const string BatteryAlignNG_D = "D工位电芯对齐度NG";
        public const string BatteryAlignNG_E = "E工位电芯对齐度NG";
        public const string BatteryShortNG_C = "C工位电芯短路测试NG";
        public const string BatteryShortNG_D = "D工位电芯短路测试NG";
        public const string BatteryShortNG_E = "E工位电芯短路测试NG";
        public const string BatteryWeighNG_C = "C工位电芯称重测试NG";
        public const string BatteryWeighNG_D = "D工位电芯称重测试NG";
        public const string BatteryWeighNG_E = "E工位电芯称重测试NG";
        public const string Other = "其他异常";

        private static readonly Dictionary<string, int> NGReasonDict = new Dictionary<string, int>
        {
            { BatteryAlignNG_C, 1 },
            { BatteryAlignNG_D, 2 },
            { BatteryAlignNG_E, 3 },
            { BatteryShortNG_C, 4 },
            { BatteryShortNG_D, 5 },
            { BatteryShortNG_E, 6 },
            { BatteryWeighNG_C, 7 },
            { BatteryWeighNG_D, 8 },
            { BatteryWeighNG_E, 9 },
            { Other, 255 }
        };

        public static int GetReasonCode(string ngReason)
        {
            if (NGReasonDict.ContainsKey(ngReason))
                return NGReasonDict[ngReason];
            else
                return 0;
        }

        public static string GetReasonCodeHex(string ngReason)
        {
            if (NGReasonDict.ContainsKey(ngReason))
                return "N" + NGReasonDict[ngReason].ToString("X2");
            else
                return "-";
        }

        public static string GetReasonDesc(int ngReason)
        {
            if (NGReasonDict.ContainsValue(ngReason))
                return NGReasonDict.Where(x => x.Value == ngReason).ToArray()[0].Key;
            else
                return "-";
        }
    }
}
