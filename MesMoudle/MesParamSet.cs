using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace MesMoudle
{
    [Serializable]
    public class ObtainProcessParDataKit
    {
        public int AnoTier_Std;
        public int AnoTier_Max;
        public int AnoTier_Min;

        public int CatTier_Std;
        public int CatTier_Max;
        public int CatTier_Min;

        public double AnoToCatDist_Up_Std;
        public double AnoToCatDist_Up_Max;
        public double AnoToCatDist_Up_Min;

        public double AnoToCatDist_Do_Std;
        public double AnoToCatDist_Do_Max;
        public double AnoToCatDist_Do_Min;

        public double SepaToCatDist_Up_Std;
        public double SepaToCatDist_Up_Max;
        public double SepaToCatDist_Up_Min;

        public double SepaToCatDist_Do_Std;
        public double SepaToCatDist_Do_Max;
        public double SepaToCatDist_Do_Min;

        public double AnoToCatDist_Lt_Std;
        public double AnoToCatDist_Lt_Max;
        public double AnoToCatDist_Lt_Min;

        public double AnoToCatDist_Rt_Std;
        public double AnoToCatDist_Rt_Max;
        public double AnoToCatDist_Rt_Min;

        public double SepaToCatDist_Lt_Std;
        public double SepaToCatDist_Lt_Max;
        public double SepaToCatDist_Lt_Min;

        public double SepaToCatDist_Rt_Std;
        public double SepaToCatDist_Rt_Max;
        public double SepaToCatDist_Rt_Min;

        public double AnoCoilTension_Std;
        public double AnoCoilTension_Max;
        public double AnoCoilTension_Min;

        public double AnoFeedLength_Std;
        public double AnoFeedLength_Max;
        public double AnoFeedLength_Min;

        public double AnoTabCoatHeight_Std;
        public double AnoTabCoatHeight_Max;
        public double AnoTabCoatHeight_Min;

        public double AnoElecWidth_Std;
        public double AnoElecWidth_Max;
        public double AnoElecWidth_Min;

        public double AnoElecHeight_Std;
        public double AnoElecHeight_Max;
        public double AnoElecHeight_Min;

        public double AnoTabWidth_Std;
        public double AnoTabWidth_Max;
        public double AnoTabWidth_Min;

        public double AnoTabHeight_Std;
        public double AnoTabHeight_Max;
        public double AnoTabHeight_Min;

        public double AnoLongShoulder_Std;
        public double AnoLongShoulder_Max;
        public double AnoLongShoulder_Min;

        public double CatCoilTension_Std;
        public double CatCoilTension_Max;
        public double CatCoilTension_Min;

        public double CatFeedLength_Std;
        public double CatFeedLength_Max;
        public double CatFeedLength_Min;

        public double CatTabCoatHeight_Std;
        public double CatTabCoatHeight_Max;
        public double CatTabCoatHeight_Min;

        public double CatElecWidth_Std;
        public double CatElecWidth_Max;
        public double CatElecWidth_Min;

        public double CatElecHeight_Std;
        public double CatElecHeight_Max;
        public double CatElecHeight_Min;

        public double CatTabWidth_Std;
        public double CatTabWidth_Max;
        public double CatTabWidth_Min;

        public double CatTabHeight_Std;
        public double CatTabHeight_Max;
        public double CatTabHeight_Min;

        public double CatLongShoulder_Std;
        public double CatLongShoulder_Max;
        public double CatLongShoulder_Min;

        public double SepaTension_Std;
        public double SepaTension_Max;
        public double SepaTension_Min;

        public double AnoToCat_LtUp_Up_Std;
        public double AnoToCat_LtUp_Up_Max;
        public double AnoToCat_LtUp_Up_Min;

        public double AnoToCat_LtUp_Lt_Std;
        public double AnoToCat_LtUp_Lt_Max;
        public double AnoToCat_LtUp_Lt_Min;

        public double AnoToCat_RtUp_Up_Std;
        public double AnoToCat_RtUp_Up_Max;
        public double AnoToCat_RtUp_Up_Min;

        public double AnoToCat_RtUp_Rt_Std;
        public double AnoToCat_RtUp_Rt_Max;
        public double AnoToCat_RtUp_Rt_Min;

        public double AnoToCat_LtDo_Do_Std;
        public double AnoToCat_LtDo_Do_Max;
        public double AnoToCat_LtDo_Do_Min;

        public double AnoToCat_LtDo_Lt_Std;
        public double AnoToCat_LtDo_Lt_Max;
        public double AnoToCat_LtDo_Lt_Min;

        public double AnoToCat_RtDo_Do_Std;
        public double AnoToCat_RtDo_Do_Max;
        public double AnoToCat_RtDo_Do_Min;

        public double AnoToCat_RtDo_Rt_Std;
        public double AnoToCat_RtDo_Rt_Max;
        public double AnoToCat_RtDo_Rt_Min;

        public double CatToSepa_LtUp_Up_Std;
        public double CatToSepa_LtUp_Up_Max;
        public double CatToSepa_LtUp_Up_Min;

        public double CatToSepa_LtUp_Lt_Std;
        public double CatToSepa_LtUp_Lt_Max;
        public double CatToSepa_LtUp_Lt_Min;

        public double CatToSepa_RtUp_Up_Std;
        public double CatToSepa_RtUp_Up_Max;
        public double CatToSepa_RtUp_Up_Min;

        public double CatToSepa_RtUp_Rt_Std;
        public double CatToSepa_RtUp_Rt_Max;
        public double CatToSepa_RtUp_Rt_Min;

        public double CatToSepa_LtDo_Do_Std;
        public double CatToSepa_LtDo_Do_Max;
        public double CatToSepa_LtDo_Do_Min;

        public double CatToSepa_LtDo_Lt_Std;
        public double CatToSepa_LtDo_Lt_Max;
        public double CatToSepa_LtDo_Lt_Min;

        public double CatToSepa_RtDo_Do_Std;
        public double CatToSepa_RtDo_Do_Max;
        public double CatToSepa_RtDo_Do_Min;

        public double CatToSepa_RtDo_Rt_Std;
        public double CatToSepa_RtDo_Rt_Max;
        public double CatToSepa_RtDo_Rt_Min;

        public bool DataReadFlag;

        public string[] GetProcessPar()
        {
            return new string[] { CatTier_Std.ToString(), AnoTier_Std.ToString(),
                                 (SepaTension_Std * 100).ToString("f0"),
                                 (CatFeedLength_Std * 100).ToString("f0"),
                                 (CatCoilTension_Std * 100).ToString("f0"),
                                 (AnoFeedLength_Std * 100).ToString("f0"),
                                 (AnoCoilTension_Std * 100).ToString("f0") };
        }
    }

    public class EquipParChangeDataKit
    {
        public string EquipParName;
        public string ParOldValue;
        public string ParNewValue;
        public DateTime ParChangeTime;
        public string ParChangeUser;

        public string[] GetColsName()
        {
            return new string[] { "参数名称", "旧参数值", "新参数值", "修改时间", "修改用户" };
        }

        public object[] GetObjectValue()
        {
            return new object[] { EquipParName, ParOldValue, ParNewValue, ParChangeTime, ParChangeUser };
        }
    }

    public class ProductInfoDataKit
    {
        public string BatteryCode;
        public string MesState;
        public string Describe;
        public string EquipCode;
        public DateTime ProductTime;

        public string[] GetColsName()
        {
            return new string[] { "电芯条码", "MES状态", "备注", "设备条码", "生产时间" };
        }

        public object[] GetObjectValue()
        {
            return new object[] { BatteryCode, MesState, Describe, EquipCode, ProductTime };
        }
    }

    public class ErrorInfoDataKit
    {
        public string ErrCode;
        public string ErrDescribe;
        public string Solution;

        public string[] GetColsName()
        {
            return new string[] { "返回代码", "中文说明", "解决方案" };
        }

        public object[] GetObjectValue()
        {
            return new object[] { ErrCode, ErrDescribe, Solution };
        }
    }

    public class UserInfoDataKit
    {
        public string UserName;
        public string Password;
        public string LimitLevel;
        public string LoginMode;
        public DateTime CreatTime;
        public string Describe;

        public string[] GetColsName()
        {
            return new string[] { "用户名", "密码", "权限等级", "登录方式", "创建时间", "备注" };
        }

        public object[] GetObjectValue()
        {
            return new object[] { UserName, Password, LimitLevel, LoginMode, CreatTime, Describe };
        }
    }

    public class IntranetInfoDataKit
    {
        public string NetIP;
        public string ComputerName;
    }

    public class LimitVerifyDataKit
    {
        public string userID;
        public string passWord;
    }

    public class NGPictureDataKit
    {
        public string picPath;
        public string uploadPath;
    }

    public class MesRequestDataKit
    {
        /// <summary>接口类型 E:设备、S:系统、U:用户等、I:IIOT、A:AMES</summary>
        public string eventType;
        /// <summary>工厂编号</summary>
        public string factoryNo;
        /// <summary>工段 C1:Cell前段、C2:Cell中段、C3:Cell后段、P:Pack段</summary>
        public string workShopSection;
        /// <summary>产线编码</summary>
        public string lineName;
        /// <summary>交易ID 时间戳(yyyymmddhhmmssSSS)+"."+5位随机数</summary>
        public string transId;
        /// <summary>事件发生时间</summary>
        public string eventTime;
        /// <summary>事件触发者 填写用户系统账号(工号),若没有则填写设备编号</summary>
        public string eventUser;
        /// <summary>设备编号</summary>
        public string machineNo;
    }

    [Serializable]
    public class MesResponseDataKit
    {
        /// <summary>工厂编号</summary>
        [Category("下发参数"), DisplayName("工厂编号"), Description("工厂编号")]
        public string factoryNo { get; set; }
        /// <summary>交易ID 请求时创建的transId</summary>
        [Category("下发参数"), DisplayName("交易ID"), Description("交易ID")]
        public string transId { get; set; }
        /// <summary>结果代码 0:成功、1:失败</summary>
        [Category("下发参数"), DisplayName("结果代码"), Description("结果代码")]
        public string resultCode { get; set; }
        /// <summary>结果说明</summary>
        [Category("下发参数"), DisplayName("结果说明"), Description("结果说明")]
        public string resultMsg { get; set; }
    }

    public class UserLoginVerifyDataKit : MesRequestDataKit
    {
        /// <summary>校验类型，C:刷卡登录模式，不需要传密码、P:密码登录模式，需要传密码</summary>
        public string checkType;
        /// <summary>账号</summary>
        public string userId;
        /// <summary>密码</summary>
        public string password;
        /// <summary>生产模式 1:在线模式、2:离线模式</summary>
        public string productionMode;
    }

    public class LoginVerifyResponseDataKit : MesResponseDataKit
    {
        /// <summary>权限等级</summary>
        public string privilegeLevel;
    }

    public class ObtainProcessingInfoDataKit : MesRequestDataKit
    {

    }

    [Serializable]
    public class ObtainProceInfoResponseDataKit : MesResponseDataKit
    {
        /// <summary>当前工序编码</summary>
        [Category("下发参数"), DisplayName("当前工序编码"), Description("当前工序编码")]
        public string currOprSequenceNo { get; set; }
        /// <summary>环境参数</summary>
        [Category("下发参数"), DisplayName("环境参数"), Description("环境参数")]
        public List<ObtainEnvironParamDataKit> environParameter { get; set; }
        /// <summary>产品参数</summary>
        [Category("下发参数"), DisplayName("产品参数"), Description("产品参数")]
        public List<ObtainProductParamDataKit> productParameter { get; set; }
        /// <summary>设备参数</summary>
        [Category("下发参数"), DisplayName("设备参数"), Description("设备参数")]
        public List<ObtainProductParamDataKit> equipmentParameter { get; set; }
        /// <summary>工单信息</summary>
        [Category("下发参数"), DisplayName("工单信息"), Description("工单信息")]
        public List<ObtainWipOrderDataKit> wipOrderData { get; set; }
        /// <summary>配方信息</summary>
        [Category("下发参数"), DisplayName("配方信息"), Description("配方信息")]
        public List<ObtainFormulaDataKit> formulaData { get; set; }
    }

    [Serializable]
    public class ObtainEnvironParamDataKit
    {
        /// <summary>参数编码</summary>
        [Category("环境参数"), DisplayName("参数编码"), Description("参数编码")]
        public string parameterNo { get; set; }
        /// <summary>参数描述</summary>
        [Category("环境参数"), DisplayName("参数描述"), Description("参数描述")]
        public string parameterName { get; set; }
        /// <summary>数据类型</summary>
        [Category("环境参数"), DisplayName("数据类型"), Description("数据类型")]
        public string dateType { get; set; }
        /// <summary>单位编码</summary>
        [Category("环境参数"), DisplayName("单位编码"), Description("单位编码")]
        public string uomCode { get; set; }
        /// <summary>公差值</summary>
        [Category("环境参数"), DisplayName("公差值"), Description("公差值")]
        public string toleranceValue { get; set; }
        /// <summary>标准值</summary>
        [Category("环境参数"), DisplayName("标准值"), Description("标准值")]
        public string standardValue { get; set; }
        /// <summary>单位描述</summary>
        [Category("环境参数"), DisplayName("单位描述"), Description("单位描述")]
        public string uomName { get; set; }
    }

    [Serializable]
    public class ObtainProductParamDataKit
    {
        /// <summary>参数编码</summary>
        [Category("加工参数"), DisplayName("参数编码"), Description("参数编码")]
        public string parameterNo { get; set; }
        /// <summary>工步</summary>
        [Category("加工参数"), DisplayName("工步"), Description("工步")]
        public string Step { get; set; }
        /// <summary>参数描述</summary>
        [Category("加工参数"), DisplayName("参数描述"), Description("参数描述")]
        public string parameterName { get; set; }
        /// <summary>数据类型</summary>
        [Category("加工参数"), DisplayName("数据类型"), Description("数据类型")]
        public string dateType { get; set; }
        /// <summary>单位编码</summary>
        [Category("加工参数"), DisplayName("单位编码"), Description("单位编码")]
        public string uomCode { get; set; }
        /// <summary>单位描述</summary>
        [Category("加工参数"), DisplayName("单位描述"), Description("单位描述")]
        public string uomName { get; set; }
        /// <summary>公差值</summary>
        [Category("加工参数"), DisplayName("公差值"), Description("公差值")]
        public string toleranceValue { get; set; }
        /// <summary>上限值</summary>
        [Category("加工参数"), DisplayName("上限值"), Description("上限值")]
        public string upperValue { get; set; }
        /// <summary>下限值</summary>
        [Category("加工参数"), DisplayName("下限值"), Description("下限值")]
        public string lowerValue { get; set; }
        /// <summary>标准值</summary>
        [Category("加工参数"), DisplayName("标准值"), Description("标准值")]
        public string standardValue { get; set; }
    }

    [Serializable]
    public class ObtainWipOrderDataKit
    {
        /// <summary>工单号</summary>
        [Category("配方信息"), DisplayName("工单号"), Description("工单号")]
        public string wipOrderNo { get; set; }
        /// <summary>成品编码</summary>
        [Category("配方信息"), DisplayName("成品编码"), Description("成品编码")]
        public string productno { get; set; }
        /// <summary>成品描述</summary>
        [Category("配方信息"), DisplayName("成品描述"), Description("成品描述")]
        public string productName { get; set; }
        /// <summary>计划数量</summary>
        [Category("配方信息"), DisplayName("计划数量"), Description("计划数量")]
        public string quantity { get; set; }
        /// <summary>BOM编码</summary>
        [Category("配方信息"), DisplayName("BOM编码"), Description("BOM编码")]
        public string BomNo { get; set; }
        /// <summary>Bom描述</summary>
        [Category("配方信息"), DisplayName("Bom描述"), Description("Bom描述")]
        public string BomName { get; set; }
        /// <summary>Bom版本</summary>
        [Category("配方信息"), DisplayName("Bom版本"), Description("Bom版本")]
        public string BomVesion { get; set; }
        /// <summary>Bom物料明细</summary>
        [Category("配方信息"), DisplayName("Bom物料明细"), Description("Bom物料明细")]
        public List<ObtainBomDataKit> BomList { get; set; }
    }

    [Serializable]
    public class ObtainBomDataKit
    {
        /// <summary>执行顺序</summary>
        [Category("Bom物料明细"), DisplayName("执行顺序"), Description("执行顺序")]
        public string seq { get; set; }
        /// <summary>工序编码</summary>
        [Category("Bom物料明细"), DisplayName("工序编码"), Description("工序编码")]
        public string oprsequenceno { get; set; }
        /// <summary>工序描述</summary>
        [Category("Bom物料明细"), DisplayName("工序描述"), Description("工序描述")]
        public string oprsequenceName { get; set; }
        /// <summary>物料编码</summary>
        [Category("Bom物料明细"), DisplayName("物料编码"), Description("物料编码")]
        public string productNo { get; set; }
        /// <summary>物料描述</summary>
        [Category("Bom物料明细"), DisplayName("物料描述"), Description("物料描述")]
        public string productName { get; set; }
        /// <summary>单位用量</summary>
        [Category("Bom物料明细"), DisplayName("单位用量"), Description("单位用量")]
        public string unitUsage { get; set; }
        /// <summary>工序用量分子</summary>
        [Category("Bom物料明细"), DisplayName("工序用量分子"), Description("工序用量分子")]
        public string molecule { get; set; }
        /// <summary>工序用量分母</summary>
        [Category("Bom物料明细"), DisplayName("工序用量分母"), Description("工序用量分母")]
        public string denominator { get; set; }
    }

    [Serializable]
    public class ObtainFormulaDataKit
    {
        /// <summary>配方编码</summary>
        [Category("配方信息"), DisplayName("配方编码"), Description("配方编码")]
        public string recipeCode { get; set; }
        /// <summary>配方版本</summary>
        [Category("配方信息"), DisplayName("配方版本"), Description("配方版本")]
        public string recipeVersion { get; set; }
        /// <summary>步骤参数集合</summary>
        [Category("配方信息"), DisplayName("步骤参数集合"), Description("步骤参数集合")]
        public List<ObtainStepParamDataKit> stepParameter { get; set; }
        /// <summary>工艺配方中的备注集合</summary>
        [Category("配方信息"), DisplayName("工艺配方备注集合"), Description("工艺配方备注集合")]
        public List<ObtainRemarkDataKit> remarksList { get; set; }
        /// <summary>工模夹具清单</summary>
        [Category("配方信息"), DisplayName("工模夹具清单"), Description("工模夹具清单")]
        public List<ObtainDieJigDataKit> dieJigList { get; set; }
    }

    [Serializable]
    public class ObtainStepParamDataKit
    {
        /// <summary>工步号</summary>
        [Category("步骤参数集合"), DisplayName("工步号"), Description("工步号")]
        public string stepNo { get; set; }
        /// <summary>操作内容</summary>
        [Category("步骤参数集合"), DisplayName("操作内容"), Description("操作内容")]
        public string operationContent { get; set; }
        /// <summary>公转标准值（rpm）</summary>
        [Category("步骤参数集合"), DisplayName("公转标准值"), Description("公转标准值")]
        public string publicTransfer { get; set; }
        /// <summary>公转公差值</summary>
        [Category("步骤参数集合"), DisplayName("公转公差值"), Description("公转公差值")]
        public string publicTolerance { get; set; }
        /// <summary>分散（rpm）</summary>
        [Category("步骤参数集合"), DisplayName("分散（rpm）"), Description("分散（rpm）")]
        public string disperse { get; set; }
        /// <summary>时间（min）</summary>
        [Category("步骤参数集合"), DisplayName("时间（min）"), Description("时间（min）")]
        public string time { get; set; }
        /// <summary>NMP（kg）标准投入量</summary>
        [Category("步骤参数集合"), DisplayName("NMP（kg）标准投入量"), Description("NMP（kg）标准投入量")]
        public string nmpInput { get; set; }
        /// <summary>NMP公差值</summary>
        [Category("步骤参数集合"), DisplayName("NMP公差值"), Description("NMP公差值")]
        public string nmpTolerance { get; set; }
        /// <summary>NMP溶液喷淋</summary>
        [Category("步骤参数集合"), DisplayName("NMP溶液喷淋"), Description("NMP溶液喷淋")]
        public string solutionSpray { get; set; }
        /// <summary>CNT(kg)标准投入量</summary>
        [Category("步骤参数集合"), DisplayName("CNT(kg)标准投入量"), Description("CNT(kg)标准投入量")]
        public string cntInput { get; set; }
        /// <summary>CNT公差值</summary>
        [Category("步骤参数集合"), DisplayName("CNT公差值"), Description("CNT公差值")]
        public string cntTolerance { get; set; }
        /// <summary>LFP标准投入量</summary>
        [Category("步骤参数集合"), DisplayName("LFP标准投入量"), Description("LFP标准投入量")]
        public string lfpInput { get; set; }
        /// <summary>LFP公差值</summary>
        [Category("步骤参数集合"), DisplayName("LFP公差值"), Description("LFP公差值")]
        public string lfpTolerance { get; set; }
        /// <summary>PVDF标准投入量</summary>
        [Category("步骤参数集合"), DisplayName("PVDF标准投入量"), Description("PVDF标准投入量")]
        public string pvdfInput { get; set; }
        /// <summary>PVDF公差值</summary>
        [Category("步骤参数集合"), DisplayName("PVDF公差值"), Description("PVDF公差值")]
        public string pvdfTolerance { get; set; }
        /// <summary>SP标准投入量</summary>
        [Category("步骤参数集合"), DisplayName("SP标准投入量"), Description("SP标准投入量")]
        public string spInput { get; set; }
        /// <summary>SP公差值</summary>
        [Category("步骤参数集合"), DisplayName("SP公差值"), Description("SP公差值")]
        public string spTolerance { get; set; }
        /// <summary>浆料温度下限（℃）</summary>
        [Category("步骤参数集合"), DisplayName("浆料温度下限"), Description("浆料温度下限")]
        public string lowerTemp { get; set; }
        /// <summary>浆料温度上限（℃）</summary>
        [Category("步骤参数集合"), DisplayName("浆料温度上限"), Description("浆料温度上限")]
        public string upperTemp { get; set; }
        /// <summary>循环水开启温度（℃）</summary>
        [Category("步骤参数集合"), DisplayName("循环水开启温度"), Description("循环水开启温度")]
        public string openingTemp { get; set; }
        /// <summary>循环水关闭温度（℃）</summary>
        [Category("步骤参数集合"), DisplayName("循环水关闭温度"), Description("循环水关闭温度")]
        public string tureTemp { get; set; }
        /// <summary>公转反转（Y/N）</summary>
        [Category("步骤参数集合"), DisplayName("公转反转（Y/N）"), Description("公转反转（Y/N）")]
        public string publicReversal { get; set; }
        /// <summary>抽真空（Y/N）</summary>
        [Category("步骤参数集合"), DisplayName("抽真空（Y/N）"), Description("抽真空（Y/N）")]
        public string vacuumPumping { get; set; }
        /// <summary>暂停（Y/N）</summary>
        [Category("步骤参数集合"), DisplayName("暂停（Y/N）"), Description("暂停（Y/N）")]
        public string suspend { get; set; }
    }

    [Serializable]
    public class ObtainRemarkDataKit
    {
        /// <summary>序号</summary>
        [Category("工艺配方备注集合"), DisplayName("序号"), Description("序号")]
        public string seq { get; set; }
        /// <summary>备注说明</summary>
        [Category("工艺配方备注集合"), DisplayName("备注说明"), Description("备注说明")]
        public string remarks { get; set; }
    }

    [Serializable]
    public class ObtainDieJigDataKit
    {
        /// <summary>物料编码</summary>
        [Category("工模夹具清单"), DisplayName("物料编码"), Description("物料编码")]
        public string productno { get; set; }
        /// <summary>物料描述</summary>
        [Category("工模夹具清单"), DisplayName("物料描述"), Description("物料描述")]
        public string productName { get; set; }
        /// <summary>数量</summary>
        [Category("工模夹具清单"), DisplayName("数量"), Description("数量")]
        public string quantity { get; set; }
    }

    public class MachStatusReportDataKit : MesRequestDataKit
    {
        /// <summary>设备状态编码 1:运行、2:暂停、3:待机、4:报警</summary>
        public string status;
    }

    public class MachAlarmReportDataKit : MesRequestDataKit
    {
        /// <summary>报警信息</summary>
        public List<MachAlarmMapDataKit> alarmList;
    }

    public class MachAlarmMapDataKit
    {
        /// <summary>报警代码</summary>
        public string alarmCode;
        /// <summary>报警类型 1:触发报警、2:报警解除</summary>
        public string status;
    }

    public class FeedingReportDataKit : MesRequestDataKit
    {
        /// <summary>原材料标签条码</summary>
        public string labelno;
        /// <summary>上料数量</summary>
        public string qty;
    }

    public class FeedingResponseDataKit : MesResponseDataKit
    {
        /// <summary>标签条码</summary>
        public string labelNumber;
        /// <summary>物料编码</summary>
        public string productNo;
        /// <summary>物料描述</summary>
        public string productName;
        /// <summary>标签数量</summary>
        public string quantity;
    }

    public class UnloadReportDataKit : MesRequestDataKit
    {
        /// <summary>原材料标签条码</summary>
        public string labelno;
        /// <summary>物料剩余数量</summary>
        public string remainingQty;
        /// <summary>是否完全消耗 1:是、2:否</summary>
        public string isconsumption;
    }

    public class MachProcParCollDataKit : MesRequestDataKit
    {
        /// <summary>工序</summary>
        public string oprSequenceNo;
        /// <summary>条码集合</summary>
        public List<MachProcSerialnoDataKit> serialnoList;
    }

    public class MachProcSerialnoDataKit
    {
        /// <summary>托盘号</summary>
        public string contaienr;
        /// <summary>条码号</summary>
        public string serialno;
        /// <summary>参数集合</summary>
        public List<MachProcParCollMapDataKit> paramnoList;
    }

    public class MachProcParCollMapDataKit
    {
        /// <summary>工步 预留字段, 填写空值, 若不区分,则填写NA</summary>
        public string workStep;
        /// <summary>通道号或腔体号或模块号 通道号或腔体号或模块号,若不区分,则传NA</summary>
        public string location;
        /// <summary>参数编号</summary>
        public string paramno;
        /// <summary>参数值</summary>
        public string paramValue;
        /// <summary>参数结果</summary>
        public string parameterResults;
        /// <summary>发生时间</summary>
        public string collectionTime;
        /// <summary>次数</summary>
        public string seq;
    }

    public class ComponentInstallDataKit : MesRequestDataKit
    {
        /// <summary>零部件信息集合</summary>
        public List<CompInstallMapDataKit> partsNoList;
    }

    public class CompInstallMapDataKit
    {
        /// <summary>通道号或腔体号或模块号 通道号或腔体号或模块号,若不区分,则传NA</summary>
        public string location;
        /// <summary>零部件编码</summary>
        public string partsNo;
        /// <summary>数量</summary>
        public string quantity;
    }

    public class CompInstallResponseDataKit : MesResponseDataKit
    {
        /// <summary>零部件信息集合</summary>
        public List<CompInstallResponseMapDataKit> partsNoList;
    }

    public class CompInstallResponseMapDataKit
    {
        /// <summary>零部件编码</summary>
        public string partsNo;
        /// <summary>物料编码</summary>
        public string productno;
        /// <summary>物料描述</summary>
        public string productName;
        /// <summary>最大使用次数</summary>
        public string maxQty;
        /// <summary>预警次数</summary>
        public string alertQty;
        /// <summary>已使用次数</summary>
        public string usedQty;
    }

    public class ComponentRemovalDataKit : MesRequestDataKit
    {
        /// <summary>零部件信息集合</summary>
        public List<CompRemovalMapDataKit> partsNoList;
    }

    public class CompRemovalMapDataKit
    {
        /// <summary>通道号或腔体号或模块号 通道号或腔体号或模块号,若不区分,则传NA</summary>
        public string location;
        /// <summary>零部件编码</summary>
        public string partsNo;
        /// <summary>状态</summary>
        public string status;
    }

    public class ToolingUsageDataKit : MesRequestDataKit
    {
        /// <summary>零部件信息集合</summary>
        public List<ToolingUsageMapDataKit> partsNoList;
    }

    public class ToolingUsageMapDataKit
    {
        /// <summary>零部件编码</summary>
        public string partsNo;
        /// <summary>使用次数</summary>
        public string useTimes;
    }

    [Serializable]
    public class InboundCheckDataKit : MesRequestDataKit
    {
        /// <summary>腔体</summary>
        public string cavity;
        /// <summary>工单号</summary>
        public string wipOrderNo;
        /// <summary>工序号</summary>
        public string oprSequenceNo;
        /// <summary>是否首工序</summary>
        public string isFirstProcess;
        /// <summary>进站条码类型 C1:胶带码、C2:24位国标码、M1:虚拟模组码(24位)、P1:24位Pack码、CN：托盘号</summary>
        public string inSnType;
        /// <summary>托盘号</summary>
        public string container;
        /// <summary>条码集合</summary>
        public List<InboundSerialnoDataKit> serialnoList;
    }

    [Serializable]
    public class InboundSerialnoDataKit
    {
        /// <summary>条码号</summary>
        public string serialno;
    }

    public class InboundResponseDataKit : MesResponseDataKit
    {
        /// <summary>条码集合</summary>
        public List<InboundResponseSerialnoDataKit> serialNoList;
    }

    public class InboundResponseSerialnoDataKit
    {
        /// <summary>条码号</summary>
        public string serialNo;
        /// <summary>是否为测试电芯</summary>
        public string istextCell;
        /// <summary>是否在线返工 1:代表是，空或者其他代表无</summary>
        public string isRework;
        /// <summary>产品参数</summary>
        public List<ObtainProductParamDataKit> productParameter;
        /// <summary>设备参数</summary>
        public List<ObtainProductParamDataKit> equipmentParameter;
    }

    [Serializable]
    public class OutboundCheckDataKit : MesRequestDataKit
    {
        /// <summary>工单号</summary>
        public string wipOrderNo;
        /// <summary>工序号</summary>
        public string oprSequenceNo;
        /// <summary>是否首工序</summary>
        public string isFirstProcess;
        /// <summary>出站条码类型 C1:胶带码、C2:24位国标码、M1:虚拟模组码(4位)、P1:Pack条码、CN:托盘号</summary>
        public string outSnType;
        /// <summary>工序类别 1:极耳焊接、2:电芯堆叠、3:模组装箱，其余工序给空值即可</summary>
        public string oprType;
        /// <summary>托盘号</summary>
        public string container;
        /// <summary>条码集合</summary>
        public List<OutboundSerialnoDataKit> serialnoList;
    }

    [Serializable]
    public class OutboundSerialnoDataKit
    {
        /// <summary>条码号</summary>
        public string serialno;
        /// <summary>生产模式</summary>
        public string ProductionMode;
        /// <summary>入站时间</summary>
        public string inboundDate;
        /// <summary>出站时间</summary>
        public string outBoundDate;
        /// <summary>档位</summary>
        public string gear;
        /// <summary>追溯层级（换码追溯层级）</summary>
        public List<OutboundLevelDataKit> traceabilityLevel;
        /// <summary>物料消耗层级</summary>
        public List<OutboundProductConsumeDataKit> ProductConsume;
        /// <summary>缺陷代码层级</summary>
        public List<OutboundReasonDataKit> reasonList;
        /// <summary>产品工艺参数</summary>
        public List<OutboundProductParDataKit> productParam;
    }

    [Serializable]
    public class OutboundLevelDataKit
    {
        /// <summary>子条码</summary>
        public string childSerialNo;
        /// <summary>位置号码</summary>
        public string slot;
    }

    [Serializable]
    public class OutboundProductConsumeDataKit
    {
        /// <summary>标签号</summary>
        public string labelNumber;
        /// <summary>精追码</summary>
        public string precisionCode;
        /// <summary>消耗数量</summary>
        public string qty;
        /// <summary>是否完全消耗</summary>
        public string isConsumed;
    }

    [Serializable]
    public class OutboundReasonDataKit
    {
        /// <summary>缺陷代码</summary>
        public string reasonCode;
    }

    [Serializable]
    public class OutboundProductParDataKit
    {
        /// <summary>参数编码</summary>
        public string parameterCode;
        /// <summary>参数值</summary>
        public string TextValue;
        /// <summary>参数结果</summary>
        public string parameterResults;
        /// <summary>次数</summary>
        public string seq;
    }
}
