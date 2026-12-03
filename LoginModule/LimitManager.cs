using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginModule
{
    public static class LimitManager
    {
        static LimitManager()
        {
            LoginHelper.Instance.LevelChangeEvent += OnLimitChanged;
            ExtraLoginHelper.Instance.LevelChangeEvent += OnLimitChanged;
        }

        private static byte GetLimitLevel()
        {
            byte limit = byte.MaxValue;

            byte internalLimit = (byte)LoginHelper.Instance.User;
            byte externalLimit = ExtraLoginHelper.Instance.User;

            byte curLimit = Math.Min(internalLimit, externalLimit);

            limit = curLimit;

            return limit;
        }

        private static string GetUerName()
        {
            string name = "匿名者";

            int internalLimit = (int)LoginHelper.Instance.User;
            int externalLimit = ExtraLoginHelper.Instance.User;

            if (internalLimit <= externalLimit)
            {
                name = LoginHelper.Instance.UserName[internalLimit];
            }
            else
            {
                if (ExtraLoginHelper.Instance.UserName.Length > externalLimit)
                {
                    name = ExtraLoginHelper.Instance.UserName[externalLimit];
                }
            }

            return name;
        }

        public static byte User => GetLimitLevel();

        public static string UserName => GetUerName();

        public static event Action LimitChangedEvent;

        public static void OnLimitChanged()
        {
            LimitChangedEvent?.Invoke();
        }
    }
}
