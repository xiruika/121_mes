using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginModule
{
    public class ExtraLoginHelper
    {
        private static ExtraLoginHelper _Instance = null;
        private static object _Lock = new object();

        /// <summary>单例模式</summary>
        public static ExtraLoginHelper Instance
        {
            get
            {
                if (_Instance == null)
                {
                    lock (_Lock)
                    {
                        if (_Instance == null)
                        {
                            _Instance = new ExtraLoginHelper();
                        }
                    }
                }

                return _Instance;
            }
        }

        private ExtraLoginHelper()
        {
            user = byte.MaxValue;
        }

        private byte user;
        public byte User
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

        public string[] UserName = new string[] { "开发者", "管理员", "工程师", "操作员", "未登录" };

        public event Action LevelChangeEvent;

        public void OnLevelChangeEvent()
        {
            LevelChangeEvent?.Invoke();
        }
    }
}
