using DataSet;
using Enity;
using LogModule;
using MYSocket;
using PLC;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComModule
{
    [Serializable]
    [ComUnit(3, EEndPortType.Signal, "权限校验")]
    public class ComUnit_LimitVerify : ComUnit
    {
        public ComUnit_LimitVerify()
        {
            CurName = "权限校验";
        }

        private AddrInfo _Address_Verify;
        [Category("地址设置"), DisplayName("触发校验地址"), Description("触发校验地址，PLC->CCD")]
        public AddrInfo Address_Verify
        {
            get => _Address_Verify;
            set
            {
                if (_Address_Verify != value)
                {
                    _Address_Verify = value;
                }
            }
        }

        private AddrInfo _Address_Logout;
        [Category("地址设置"), DisplayName("触发注销地址"), Description("触发注销地址，PLC->CCD")]
        public AddrInfo Address_Logout
        {
            get => _Address_Logout;
            set
            {
                if (_Address_Logout != value)
                {
                    _Address_Logout = value;
                }
            }
        }

        private AddrInfo _Address_UserID;
        [Category("地址设置"), DisplayName("用户账号地址"), Description("用户账号地址，PLC->MES")]
        public AddrInfo Address_UserID
        {
            get => _Address_UserID;
            set
            {
                if (_Address_UserID != value)
                {
                    _Address_UserID = value;
                }
            }
        }

        private int _ID_MaxLength;
        [Category("地址设置"), DisplayName("用户账号长度"), Description("用户账号的最大长度，超过该长度则表示账号无效")]
        public int ID_MaxLength
        {
            get => _ID_MaxLength;
            set
            {
                if (_ID_MaxLength != value)
                {
                    _ID_MaxLength = value;
                }
            }
        }

        private bool _IsSendResult = false;
        [Category("反馈设置"), DisplayName("是否发送结果"), Description("权限校验结果是否发送给PLC")]
        public bool IsSendResult
        {
            get => _IsSendResult;
            set => _IsSendResult = value;
        }

        private AddrInfo _Address_Result;
        [Category("反馈设置"), DisplayName("结果写入地址"), Description("结果写入地址，MES->PLC")]
        public AddrInfo Address_Result
        {
            get => _Address_Result;
            set => _Address_Result = value;
        }

        private bool _IsSendLimit = false;
        [Category("反馈设置"), DisplayName("是否发送权限"), Description("校验成功的权限等级是否发送给PLC")]
        public bool IsSendLimit
        {
            get => _IsSendLimit;
            set => _IsSendLimit = value;
        }

        private AddrInfo _Address_Limit;
        [Category("反馈设置"), DisplayName("权限写入地址"), Description("权限写入地址，MES->PLC")]
        public AddrInfo Address_Limit
        {
            get => _Address_Limit;
            set => _Address_Limit = value;
        }

        private bool _IsSendUserName = false;
        [Category("反馈设置"), DisplayName("是否发送用户名"), Description("校验成功的用户名是否发送给PLC")]
        public bool IsSendUserName
        {
            get => _IsSendUserName;
            set => _IsSendUserName = value;
        }

        private AddrInfo _Address_UserName;
        [Category("反馈设置"), DisplayName("用户名写入地址"), Description("用户名写入地址，MES->PLC")]
        public AddrInfo Address_UserName
        {
            get => _Address_UserName;
            set => _Address_UserName = value;
        }

        public override bool Execute()
        {
            if (!Enable) return false;

            bool ret = false;

            if (_Address_Verify != null && !string.IsNullOrEmpty(_Address_Verify.AddrLabel))
            {
                object[] value = null;
                bool flag = EndPort.Client.Read(ref value, _Address_Verify);
                if (flag && value[0] is int state)
                {
                    if (state == 1)
                    {
                        flag = EndPort.Client.Write(_Address_Verify, "0");

                        if (flag)
                        {
                            value = null;
                            flag = EndPort.Client.Read(ref value, _Address_UserID);
                            if (flag && value[0] is string account)
                            {
                                if (account.Length > ID_MaxLength)
                                {
                                    flag = EndPort.Client.Write(_Address_Result, "3");
                                }
                                else
                                {
                                    PublicVar.Instance.VerifyAccount = account;
                                    PublicVar.Instance.VerifyFlag = true;
                                }
                            }
                        }
                    }

                    ret = flag;
                }
            }
            else
                ret = false;

            if (_Address_Logout != null && !string.IsNullOrEmpty(_Address_Logout.AddrLabel))
            {
                object[] value = null;
                bool flag = EndPort.Client.Read(ref value, _Address_Logout);
                if (flag && value[0] is int state)
                {
                    if (state == 1)
                    {
                        if (EndPort.Client.Write(_Address_Logout, "0"))
                            flag = Write("1", new string[] { "-1", "未登录" });
                    }

                    ret = flag && ret;
                }
            }
            else
                ret = false;

            return ret;
        }

        public override bool Write(string result, string[] data)
        {
            if (!Enable) return false;

            bool ret = true;

            if (!string.IsNullOrEmpty(result) && result == "1")
            {
                if (IsSendLimit)
                {
                    if (_Address_Limit != null && data != null && data.Length >= 2)
                    {
                        string dataInfo = $"PLC地址:{_Address_Limit.AddrLabel}  发送权限:{data[0]}";
                        TransferLogDataKit infoData = new TransferLogDataKit("MES->PLC", dataInfo);
                        ALogHelper.ReceiveLogData(infoData);
                        Logger.Data.ReceiveTransferData(infoData);

                        ret = EndPort.Client.Write(_Address_Limit, data[0]);
                    }
                    else
                        ret = false;
                }

                if (IsSendUserName)
                {
                    if (_Address_UserName != null &&  data != null && data.Length >= 2)
                    {
                        string dataInfo = $"PLC地址:{_Address_UserName.AddrLabel}  发送用户名:{data[1]}";
                        TransferLogDataKit infoData = new TransferLogDataKit("MES->PLC", dataInfo);
                        ALogHelper.ReceiveLogData(infoData);
                        Logger.Data.ReceiveTransferData(infoData);

                        ret = EndPort.Client.Write(_Address_UserName, data[1]) && ret;
                    }
                    else
                        ret = false;
                }
            }

            if (IsSendResult)
            {
                if (_Address_Result != null && !string.IsNullOrEmpty(result))
                {
                    string dataInfo = $"PLC地址:{_Address_Result.AddrLabel}  发送结果:{result}";
                    TransferLogDataKit infoData = new TransferLogDataKit("MES->PLC", dataInfo);
                    ALogHelper.ReceiveLogData(infoData);
                    Logger.Data.ReceiveTransferData(infoData);

                    ret = EndPort.Client.Write(_Address_Result, result) && ret;
                }
                else
                    ret = false;
            }

            return ret;
        }
    }
}
