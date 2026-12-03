using ComModule;
using Enity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LoginModule
{
    public class LoginHelper
    {
        private static LoginHelper _Instance = null;
        private static object _Lock = new object();
        /// <summary>INI配置文件默认地址</summary>
        public static string ConfigPath = Application.StartupPath + "\\UserInfo.ini";

        /// <summary>单例模式</summary>
        public static LoginHelper Instance
        {
            get
            {
                if (_Instance == null)
                {
                    lock (_Lock)
                    {
                        if (_Instance == null)
                        {
                            _Instance = new LoginHelper();
                        }
                    }
                }

                return _Instance;
            }
        }

        private LoginHelper()
        {
            user = EUserLevel.E_None;

            cryptoHelper = new CryptoHelper(Encoding.GetEncoding("GB2312"));
            cryptoHelper.DESKey = Encoding.UTF8.GetBytes("LOGINUSE");
            cryptoHelper.DESIV = Encoding.UTF8.GetBytes("ENCRYPTS");
        }

        private EUserLevel user;
        public EUserLevel User
        {
            get { return user; }
            set
            {
                if (user != value)
                {
                    user = value;
                    OnLevelChangeEvent();
                }
            }
        }

        public Action LevelChangeEvent;

        public string[] UserName = new string[(int)EUserLevel.E_All];
        public string[] PassWord = new string[(int)EUserLevel.E_All];
        private CryptoHelper cryptoHelper;

        public Dictionary<string, int> UserLimitDict = new Dictionary<string, int>()
        {
            {"开发者", 4 },
            {"管理员", 3 },
            {"工程师", 2 },
            {"操作员", 1 }
        };

        public void Init()
        {
            for (int i = 0; i < PassWord.Length; i++)
            {
                switch (i)
                {
                    case 0:
                        UserName[i] = "开发者";
                        PassWord[i] = "develop";
                        break;
                    case 1:
                        UserName[i] = "管理员";
                        PassWord[i] = "admin";
                        break;
                    case 2:
                        UserName[i] = "工程师";
                        PassWord[i] = "123";
                        break;
                    case 3:
                        UserName[i] = "操作员";
                        PassWord[i] = "123456";
                        break;
                    case 4:
                        UserName[i] = "未登录";
                        PassWord[i] = "";
                        break;
                    default:
                        break;
                }
            }
        }

        public bool VerifyUser(string user)
        {
            bool ret = false;

            for (int i = 0; i < UserName.Length; i++)
            {
                if (UserName[i] == user)
                {
                    ret = true;
                    break;
                }
            }

            return ret;
        }

        public bool VerifyPassWord(string user, string pw, bool isLogin = true)
        {
            bool ret = false;

            EUserLevel level = EUserLevel.E_None;
            for (int i = 0; i < UserName.Length; i++)
            {
                if (UserName[i] == user)
                {
                    level = (EUserLevel)i;
                    break;
                }
            }

            if (PassWord[(int)level] == pw || level == EUserLevel.E_None)
            {
                if (isLogin)
                    this.User = level;

                ret = true;
            }

            return ret;
        }

        public bool ResetPassWord(string user, string pw)
        {
            bool ret = false;

            EUserLevel level = EUserLevel.E_None;
            for (int i = 0; i < UserName.Length; i++)
            {
                if (UserName[i] == user)
                {
                    level = (EUserLevel)i;
                    break;
                }
            }

            if (level != EUserLevel.E_None)
            {
                PassWord[(int)level] = pw;
                ret = SaveUserInfo(true);
            }

            return ret;
        }

        public bool LoadUserInfo()
        {
            bool ret = false;
            try
            {
                Init();

                for (int i = 0; i < (int)EUserLevel.E_None; i++)
                {
                    string password = INIHelper.ReadString(ConfigPath, "UserInfo", ((EUserLevel)i).ToString(), PassWord[i]);

                    if (password != PassWord[i])
                        PassWord[i] = cryptoHelper.DecryptDES(password);
                }

                ret = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载用户参数异常:" + ex.Message);
            }

            return ret;
        }

        public bool SaveUserInfo(bool delete = false)
        {
            bool ret = false;
            try
            {
                if (delete)
                    INIHelper.EmptySection(ConfigPath, "UserInfo");

                for (int i = 0; i < (int)EUserLevel.E_None; i++)
                {
                    string password = cryptoHelper.EncryptDES(PassWord[i]);
                    INIHelper.WriteString(ConfigPath, "UserInfo", ((EUserLevel)i).ToString(), password);
                }

                FileInfo fi = new FileInfo(ConfigPath);
                if (fi.Exists)
                {
                    if (fi.Attributes != FileAttributes.Hidden)
                        fi.Attributes = FileAttributes.Hidden;
                }

                ret = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("保存用户参数异常:" + ex.Message);
            }

            return ret;
        }

        public void OnLevelChangeEvent()
        {
            LevelChangeEvent?.Invoke();
        }
    }
}
