using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Enity
{
    public class IPHelper
    {
        public static string IPRex = "((?:(?:25[0-5]|2[0-4]\\d|((1\\d{2})|([1-9]?\\d)))\\.){3}(?:25[0-5]|2[0-4]\\d|((1\\d{2})|([1-9]?\\d)))$)";

        public static string HostName = Dns.GetHostName();

        public static IPAddress[] IPAddressList = Dns.GetHostAddresses(HostName);

        public static IPAddress[] IPV4List = GetLocalIPV4List();

        public static List<string> LocalIPList = GetLocalIPList();

        public static IPAddress[] IPV6List = GetLocalIPV6List();

        public static string LocalIP = GetLocalIP();

        public static string LocalIPSegment = GetIPSegment(LocalIP);

        public static string LocalIPBroadcast = GetIPBroadcast(LocalIP);

        public static string LocalIPPrefix = GetIPPrefix(LocalIP);

        public static string LocalIPSuffix = GetIPSuffix(LocalIP);

        public static string LocalIPs = GetLocalIPString();

        public static IPAddress[] GetLocalIPV4List()
        {
            if (IPAddressList == null || IPAddressList.Length == 0)
            {
                return null;
            }
            try
            {
                return IPAddressList.Where((IPAddress ip) => ip.AddressFamily == AddressFamily.InterNetwork).ToArray();
            }
            catch
            {
                return null;
            }
        }

        public static IPAddress[] GetLocalIPV6List()
        {
            if (IPAddressList == null || IPAddressList.Length == 0)
            {
                return null;
            }
            try
            {
                return IPAddressList.Where((IPAddress ip) => ip.AddressFamily == AddressFamily.InterNetworkV6).ToArray();
            }
            catch
            {
                return null;
            }
        }

        public static List<string> GetLocalIPList()
        {
            List<string> list = new List<string>(IPV4List.Length);
            if (IPV4List != null && IPV4List.Length != 0)
            {
                IPAddress[] iPV4List = IPV4List;
                foreach (IPAddress iPAddress in iPV4List)
                {
                    list.Add(iPAddress.ToString());
                }
            }
            return list;
        }

        public static string GetLocalIP()
        {
            if (IPV4List != null && IPV4List.Length != 0 && IPV4List[IPV4List.Length - 1] != null)
            {
                return IPV4List[IPV4List.Length - 1].ToString();
            }
            return "";
        }

        public static string GetLocalIPString()
        {
            StringBuilder stringBuilder = new StringBuilder(60);
            int num = 0;
            IPAddress[] iPV4List = IPV4List;
            foreach (IPAddress iPAddress in iPV4List)
            {
                stringBuilder.Append(iPAddress.ToString()).Append("  ");
                num++;
            }
            return stringBuilder.ToString();
        }

        public static bool IsIP(string ip)
        {
            return new Regex(IPRex).IsMatch(ip);
        }

        public static string CheckIP(string startIP, string endIP)
        {
            string text = (IsIP(startIP) ? "" : "不");
            string text2 = (IsIP(endIP) ? "" : "不");
            return "起始IP地址" + text + "合法，结束IP地址" + text2 + "合法";
        }

        public static string GetIPSegment(string ip)
        {
            return GetIPPrefix(ip) + ".0";
        }

        public static string GetIPBroadcast(string ip)
        {
            return GetIPPrefix(ip) + ".255";
        }

        public static string GetIPPrefix(string ip)
        {
            try
            {
                string[] array = ip.Split('.');
                return array[0] + "." + array[1] + "." + array[2];
            }
            catch
            {
                return "0.0.0";
            }
        }

        public static string GetIPSuffix(string ip)
        {
            try
            {
                string[] array = ip.Split('.');
                return array[3];
            }
            catch
            {
                return "0";
            }
        }

        public static int GetIPSuffixNumber(string ip)
        {
            string iPSuffix = GetIPSuffix(ip);
            return int.Parse(iPSuffix);
        }

        public static long ToLong(string ip)
        {
            string[] array = ip.Split('.');
            long num = 0L;
            for (int i = 0; i < array.Length; i++)
            {
                num += (long)((double)int.Parse(array[i]) * Math.Pow(255.0, array.Length - 1 - i));
            }
            return num;
        }

        public static string[] GetIPRange(string startIP, string endIP)
        {
            string iPPrefix = GetIPPrefix(startIP);
            int num = int.Parse(GetIPSuffix(startIP));
            int num2 = int.Parse(GetIPSuffix(endIP));
            int num3;
            int num4;
            if (num2 < num)
            {
                num3 = num2;
                num4 = num;
            }
            else
            {
                num3 = num;
                num4 = num2;
            }
            string[] array = new string[num4 - num3 + 1];
            int num5 = 0;
            for (int i = num3; i <= num4; i++)
            {
                array[num5] = $"{iPPrefix}.{i}";
                num5++;
            }
            return array;
        }

        public static string GetMacList()
        {
            try
            {
                string text = ProcessHelper.Cmd2("arp -a");
                string[] source = text.Split(new string[1] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);
                string[] array = source.Where((string s) => !string.IsNullOrEmpty(s)).ToArray();
                StringBuilder stringBuilder = new StringBuilder(200);
                for (int i = 0; i < array.Length; i++)
                {
                    if (i > 2 && i != array.Length - 1)
                    {
                        string value = array[i];
                        stringBuilder.Append(value).Append(Environment.NewLine);
                    }
                }
                return stringBuilder.ToString();
            }
            catch
            {
                return "获取Mac地址表失败";
            }
        }
    }
}
