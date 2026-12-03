using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Enity
{
    #region 类说明
    /* 
     * 引用命名空间(using AppUtilityLib)
     * 针对INI文件的API操作方法，其中的节点（Section)、键（KEY）都不区分大小写 
     * 如果指定的INI文件不存在，会自动创建该文件。 
     *  
     * CharSet定义的时候使用了什么类型，在使用相关方法时必须要使用相应的类型 
     *      例如 GetPrivateProfileSectionNames声明为CharSet.Auto,那么就应该使用 Marshal.PtrToStringAuto来读取相关内容 
     *      如果使用的是CharSet.Ansi，就应该使用Marshal.PtrToStringAnsi来读取内容 
     */
    #endregion

    public class INIHelper
    {
        #region INI文件操作
        #region 使用实例
        //string iniFile = "F:\\TestIni.ini";
        ////写入/更新键值   
        //bool bDocked = true;
        //INIHelper.INIWriteValue(iniFile, "Desktop", "Color", "Red");
        //INIHelper.INIWriteValue(iniFile, "Desktop", "Width", "1000");
        //INIHelper.INIWriteValue(iniFile, "Desktop", "Height", "800");
        ////INIHelper.INIWriteItems(iniFile, "Desktop", "Scale =10000:1");
        //INIHelper.INIWriteValue(iniFile, "Toolbar", "Items", "Save,Delete,Open");
        //INIHelper.INIWriteBool(iniFile, "Toolbar", "Dock", bDocked);
        //INIHelper.INIWriteInteger(iniFile, "File", "Size", 4096);
        ////写入一批键值   
        //INIHelper.INIWriteItems(iniFile, "Menu", "File=文件\0View=视图\0Edit=编辑");
        ////获取指节点中的所有项   
        //string[] items = INIHelper.INIGetAllItems(iniFile, "Menu");
        //string[] values = INIHelper.INIGetStringValues(iniFile, "Menu");
        //int Size = INIHelper.INIReadInteger(iniFile, "File", "Size", 0);
        //bool isDocked = INIHelper.INIReadBool(iniFile, "Toolbar", "booll", !bDocked);
        ////获取指定节点中所有的键   
        //string[] keys = INIHelper.INIGetAllItemKeys(iniFile, "Menu");
        ////获取指定KEY的值   
        //string value = INIHelper.INIGetStringValue(iniFile, "Toolbar", "Items", null);
        ////获取文件中所有的节点   
        //string[] sections = INIHelper.INIGetAllSectionNames(iniFile);
        ////获取指定节点中所有的键 
        //System.Collections.Specialized.StringCollection _keys = new System.Collections.Specialized.StringCollection();
        //INIHelper.INIReadSectionKeys(iniFile, "Toolbar", _keys);
        ////获取指定节点中所有的键值
        //System.Collections.Specialized.StringCollection _values = new System.Collections.Specialized.StringCollection();
        //INIHelper.INIReadSectionValues(iniFile, "toolbar", _values);
        ////删除指定的KEY   
        //INIHelper.INIDeleteKey(iniFile, "desktop", "color");
        //INIHelper.KeyValueExist(iniFile, "desktop", "color");
        ////删除指定的节点   
        //INIHelper.INIDeleteSection(iniFile, "menu");
        ////清空指定的节点   
        //INIHelper.INIEmptySection(iniFile, "toolbar"); 
        #endregion

        #region API声明
        /// <summary>   
        /// 获取所有节点名称(Section)   
        /// </summary>   
        /// <param name="lpszReturnBuffer">存放节点名称的内存地址,每个节点之间用\0分隔</param>   
        /// <param name="nSize">内存大小(characters)</param>   
        /// <param name="lpFileName">Ini文件</param>   
        /// <returns>内容的实际长度,为0表示没有内容,为nSize-2表示内存大小不够</returns>   
        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        private static extern uint GetPrivateProfileSectionNames(IntPtr lpszReturnBuffer, uint nSize, string lpFileName);

        /// <summary>   
        /// 获取某个指定节点(Section)中所有KEY和Value   
        /// </summary>   
        /// <param name="lpAppName">节点名称</param>   
        /// <param name="lpReturnedString">返回值的内存地址,每个之间用\0分隔</param>   
        /// <param name="nSize">内存大小(characters)</param>   
        /// <param name="lpFileName">Ini文件</param>   
        /// <returns>内容的实际长度,为0表示没有内容,为nSize-2表示内存大小不够</returns>   
        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        private static extern uint GetPrivateProfileSection(string lpAppName, IntPtr lpReturnedString, uint nSize, string lpFileName);

        /// <summary>   
        /// 读取INI文件中指定的Key的值   
        /// </summary>   
        /// <param name="lpAppName">节点名称。如果为null,则读取INI中所有节点名称,每个节点名称之间用\0分隔</param>   
        /// <param name="lpKeyName">Key名称。如果为null,则读取INI中指定节点中的所有KEY,每个KEY之间用\0分隔</param>   
        /// <param name="lpDefault">读取失败时的默认值</param>   
        /// <param name="lpReturnedString">读取的内容缓冲区，读取之后，多余的地方使用\0填充</param>   
        /// <param name="nSize">内容缓冲区的长度</param>   
        /// <param name="lpFileName">INI文件名</param>   
        /// <returns>实际读取到的长度</returns>   
        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        private static extern uint GetPrivateProfileString(string lpAppName, string lpKeyName, string lpDefault, [In, Out] char[] lpReturnedString, uint nSize, string lpFileName);

        //另一种声明方式,使用 StringBuilder 作为缓冲区类型的缺点是不能接受\0字符，会将\0及其后的字符截断,   
        //所以对于lpAppName或lpKeyName为null的情况就不适用   
        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        private static extern uint GetPrivateProfileString(string lpAppName, string lpKeyName, string lpDefault, StringBuilder lpReturnedString, uint nSize, string lpFileName);

        //再一种声明，使用string作为缓冲区的类型同char[]   
        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        private static extern uint GetPrivateProfileString(string lpAppName, string lpKeyName, string lpDefault, string lpReturnedString, uint nSize, string lpFileName);

        /// <summary>   
        /// 将指定的键值对写到指定的节点，如果已经存在则替换。   
        /// </summary>   
        /// <param name="lpAppName">节点，如果不存在此节点，则创建此节点</param>   
        /// <param name="lpString">Item键值对，多个用\0分隔,形如key1=value1\0key2=value2   
        /// <para>如果为string.Empty，则删除指定节点下的所有内容，保留节点</para>   
        /// <para>如果为null，则删除指定节点下的所有内容，并且删除该节点</para>   
        /// </param>   
        /// <param name="lpFileName">INI文件</param>   
        /// <returns>是否成功写入</returns>   
        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        [return: MarshalAs(UnmanagedType.Bool)]     //可以没有此行   
        private static extern bool WritePrivateProfileSection(string lpAppName, string lpString, string lpFileName);

        /// <summary>   
        /// 将指定的键和值写到指定的节点，如果已经存在则替换   
        /// </summary>   
        /// <param name="lpAppName">节点名称</param>   
        /// <param name="lpKeyName">键名称。如果为null，则删除指定的节点及其所有的项目</param>   
        /// <param name="lpString">值内容。如果为null，则删除指定节点中指定的键。</param>   
        /// <param name="lpFileName">INI文件</param>   
        /// <returns>操作是否成功</returns>   
        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool WritePrivateProfileString(string lpAppName, string lpKeyName, string lpString, string lpFileName);

        [DllImport("kernel32")]
        private static extern int GetPrivateProfileString(string section, string key, string def, byte[] retVal, int size, string filePath);
        #endregion

        #region 封装

        #region 创建文件
        /// <summary>
        /// 创建文件
        /// </summary>
        /// <param name="iniPath">文件路径</param>
        public static void CreateINI(string iniPath)
        {
            if (!File.Exists(iniPath))
            {
                string strDir = iniPath.Remove(iniPath.LastIndexOf('\\'));
                if (!Directory.Exists(strDir))
                {
                    Directory.CreateDirectory(strDir);//先创建目录，再创建文件，以防报错
                }
                try
                {
                    //FileStream fs = new FileStream(strPath, FileMode.Create);//二者都行
                    FileStream fs = File.Create(iniPath);
                    fs.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("文件创建失败:" + ex.ToString(), "错误提示", MessageBoxButtons.OK);
                }
                finally
                {

                }
            }
        }
        #endregion

        #region 判断INI文件是否存在，如果不存在，则创建
        ///// <summary>
        ///// 判断INI文件是否存在，如果不存在，则创建
        ///// </summary>
        ///// <param name="iniPath">Ini文件</param>
        ///// <returns></returns>
        //public static bool INIFileExist(string iniPath)
        //{
        //    // 判断文件是否存在 
        //    FileInfo fileInfo = new FileInfo(iniPath);

        //    //Todo:搞清枚举的用法 
        //    if (!fileInfo.Exists)
        //    {
        //        CreateINI(iniPath);

        //        //文件不存在，建立文件 
        //        System.IO.StreamWriter sw = new System.IO.StreamWriter(iniPath, false, System.Text.Encoding.Default);
        //        try
        //        {
        //            sw.Write("#新建配置档案#");
        //            sw.Close();
        //            return true;
        //        }
        //        catch
        //        {
        //            return false;
        //        }
        //    }
        //    return true;
        //}
        #endregion

        #region 读取INI文件中指定INI文件中的所有节点名称(Section)
        /// <summary>   
        /// 读取INI文件中所有节点名称(Section)   
        /// </summary>   
        /// <param name="iniPath">Ini文件</param>   
        /// <returns>所有节点,没有内容返回string[0]</returns>   
        public static string[] GetAllSection(string iniPath)
        {
            uint MAX_BUFFER = 32767;    //默认为32767   

            string[] sections = new string[0];      //返回值   

            //申请内存   
            IntPtr pReturnedString = Marshal.AllocCoTaskMem((int)MAX_BUFFER * sizeof(char));
            uint bytesReturned = GetPrivateProfileSectionNames(pReturnedString, MAX_BUFFER, iniPath);
            if (bytesReturned != 0)
            {
                //读取指定内存的内容   
                string local = Marshal.PtrToStringAuto(pReturnedString, (int)bytesReturned).ToString();

                //每个节点之间用\0分隔,末尾有一个\0   
                sections = local.Split(new char[] { '\0' }, StringSplitOptions.RemoveEmptyEntries);
            }

            //释放内存   
            Marshal.FreeCoTaskMem(pReturnedString);

            return sections;
        }

        /// <summary>   
        /// 获取INI文件中指定节点(Section)中的所有条目(key=value形式)   
        /// </summary>   
        /// <param name="iniPath">Ini文件</param>   
        /// <param name="section">段，格式[]</param>   
        /// <returns>指定节点中的所有项目,没有内容返回string[0]</returns>   
        public static string[] GetAllKeyValues(string iniPath, string section)
        {
            //返回值形式为 key=value,例如 Color=Red   
            uint MAX_BUFFER = 32767;    //默认为32767   

            string[] items = new string[0];      //返回值   

            //分配内存   
            IntPtr pReturnedString = Marshal.AllocCoTaskMem((int)MAX_BUFFER * sizeof(char));

            uint bytesReturned = GetPrivateProfileSection(section, pReturnedString, MAX_BUFFER, iniPath);

            if (!(bytesReturned == MAX_BUFFER - 2) || (bytesReturned == 0))
            {

                string returnedString = Marshal.PtrToStringAuto(pReturnedString, (int)bytesReturned);
                items = returnedString.Split(new char[] { '\0' }, StringSplitOptions.RemoveEmptyEntries);
            }

            Marshal.FreeCoTaskMem(pReturnedString);     //释放内存   

            return items;
        }
        #endregion

        #region 获取INI文件中指定节点(Section)中的所有key
        /// <summary>   
        /// 获取INI文件中指定节点(Section)中的所有key  
        /// </summary>   
        /// <param name="iniPath">Ini文件</param>   
        /// <param name="section">段，格式[]</param>   
        /// <returns>如果没有内容,反回string[0]</returns>   
        public static string[] GetAllKeys(string iniPath, string section)
        {
            string[] value = new string[0];
            const int SIZE = 1024 * 10;

            if (string.IsNullOrEmpty(section))
            {
                throw new ArgumentException("必须指定节点名称", "section");
            }

            char[] chars = new char[SIZE];
            uint bytesReturned = GetPrivateProfileString(section, null, null, chars, SIZE, iniPath);

            if (bytesReturned != 0)
            {
                value = new string(chars).Split(new char[] { '\0' }, StringSplitOptions.RemoveEmptyEntries);
            }
            chars = null;

            return value;
        }
        #endregion

        #region 读取INI文件中指定节点(section)中所有key的值(value)
        /// <summary>
        /// 读取INI文件中指定节点(section)中所有key的值
        /// </summary>
        /// <param name="iniPath">Ini文件</param>
        /// <param name="section">段，格式[]</param>
        /// <returns>返回string类型的section组或键值组</returns>
        public static string[] GetAllValues(string iniPath, string section)
        {
            UInt32 MAX_BUFFER = 32767;
            string[] items = new string[0];
            IntPtr pReturnedString = Marshal.AllocCoTaskMem((int)MAX_BUFFER * sizeof(char));
            UInt32 bytesReturned = GetPrivateProfileSection(section, pReturnedString, MAX_BUFFER, iniPath);
            if (!(bytesReturned == MAX_BUFFER - 2) || (bytesReturned == 0))
            {
                string returnedString = Marshal.PtrToStringAuto(pReturnedString, (int)bytesReturned);
                items = returnedString.Split(new char[] { '\0' }, StringSplitOptions.RemoveEmptyEntries);
            }
            Marshal.FreeCoTaskMem(pReturnedString);
            #region 下面是去除‘key=’只取key值
            //char[] trimChar = new char[2] { char.Parse(key), '=' };
            for (int i = 0; i < items.Length; i++)
            {
                items[i] = items[i].Substring(items[i].IndexOf('=') + 1);
            }
            #endregion
            return items;
        }
        #endregion

        #region 从Ini文件中，将所有的section名称添加到列表中
        /// <summary>
        /// 从Ini文件中，将所有的section名称添加到列表中
        /// </summary>
        /// <param name="iniPath">INI文件</param>
        /// <param name="sectionList">段名集合</param>
        public static void ReadSections(string iniPath, StringCollection sectionList)
        {
            //Note:必须得用Bytes来实现，StringBuilder只能取到第一个section 
            byte[] Buffer = new byte[65535];
            int bufLen = 0;
            bufLen = GetPrivateProfileString(null, null, null, Buffer, Buffer.GetUpperBound(0), iniPath);
            GetStringsFromBuffer(Buffer, bufLen, sectionList);
        }
        #endregion        

        #region 从Ini文件中，将指定的section名称中的所有key添加到列表中
        /// <summary>
        /// 从Ini文件中，将指定的section名称中的所有key添加到列表中
        /// </summary>
        /// <param name="iniPath">INI文件</param>
        /// <param name="section">段，格式[]</param>
        /// <param name="keys">key字符集</param> 
        public static void ReadSectionKeys(string iniPath, string section, StringCollection keys)
        {
            Byte[] Buffer = new Byte[16384];
            keys.Clear();
            int bufLen = GetPrivateProfileString(section, null, null, Buffer, Buffer.GetUpperBound(0), iniPath);
            //对section进行解析 
            GetStringsFromBuffer(Buffer, bufLen, keys);
        }
        #endregion        

        #region 从Ini文件中，将指定的section名称中的所有key的值(value)添加到列表中
        /// <summary>
        /// 从Ini文件中，将指定的section名称中的所有key的值(value)添加到列表中
        /// </summary>
        /// <param name="iniPath">INI文件</param>
        /// <param name="section">段，格式[]</param>
        /// <param name="values">键值字符集</param>
        public static void ReadSectionValues(string iniPath, string section, StringCollection values)
        {
            StringCollection KeyList = new StringCollection();
            ReadSectionKeys(iniPath, section, KeyList);
            values.Clear();
            foreach (string key in KeyList)
            {
                values.Add(ReadString(iniPath, section, key, null));
            }
        }
        #endregion        

        #region 将指定缓冲区字符解析成字符集
        /// <summary>
        /// 将指定缓冲区字符解析成字符集
        /// </summary>
        /// <param name="buffer">缓冲区</param>
        /// <param name="bufLen">缓冲区大小</param>
        /// <param name="strings">字符集</param>
        private static void GetStringsFromBuffer(Byte[] buffer, int bufLen, StringCollection strings)
        {
            strings.Clear();
            if (bufLen != 0)
            {
                int start = 0;
                for (int i = 0; i < bufLen; i++)
                {
                    if ((buffer[i] == 0) && ((i - start) > 0))
                    {
                        String s = Encoding.GetEncoding(0).GetString(buffer, start, i - start);
                        strings.Add(s);
                        start = i + 1;
                    }
                }
            }
        }
        #endregion

        #region 将指定的键值对写到指定的节点，如果已经存在则替换
        /// <summary>   
        /// 将指定的键值对写到指定的节点，如果已经存在则替换   
        /// </summary>   
        /// <param name="iniPath">INI文件</param>   
        /// <param name="section">段，格式[]</param>   
        /// <param name="items">键值对，多个用\0分隔,形如key1=value1\0key2=value2</param>   
        /// <returns></returns>   
        public static bool WriteItems(string iniPath, string section, string items)
        {
            if (string.IsNullOrEmpty(section))
            {
                throw new ArgumentException("必须指定节点名称", "section");
            }

            if (string.IsNullOrEmpty(items))
            {
                throw new ArgumentException("必须指定键值对", "items");
            }

            return WritePrivateProfileSection(section, items, iniPath);
        }
        #endregion

        #region 指定节点写入指定的键及值(bool)。如果已经存在，则替换。如果没有则创建
        /// <summary>   
        /// 指定节点写入指定的键及值(bool)。如果已经存在，则替换。如果没有则创建  
        /// </summary>   
        /// <param name="iniPath">INI文件</param>   
        /// <param name="section">段，格式[]</param>   
        /// <param name="key">键</param>   
        /// <param name="value">值(bool)</param>   
        /// <returns>操作是否成功</returns> 
        public static bool WriteBool(string iniPath, string section, string key, bool value)
        {
            return WriteString(iniPath, section, key, value ? "1" : "0");
        }
        #endregion

        #region 读取INI文件中指定KEY的bool值
        /// <summary>   
        /// 读取INI文件中指定KEY的bool值
        /// </summary>   
        /// <param name="iniPath">INI文件</param>   
        /// <param name="section">段，格式[]</param>   
        /// <param name="key">键</param>   
        /// <param name="defValue">如果没此KEY所使用的默认值(bool)</param>   
        /// <returns>如果读取不成功，则返回默认值(defValue)</returns> 
        public static bool ReadBool(string iniPath, string section, string key, bool defValue)
        {
            try
            {
                string str = ReadString(iniPath, section, key, defValue.ToString());
                str = str.Trim();
                str = str.ToLower();
                if (str == "true" || str == "1")
                    return true;
                else if (str == "false" || str == "0")
                    return false;
                else if (str == "")
                    return defValue;
                else
                {
                    int n = int.Parse(str);
                    if (n > 0)
                        return true;
                    else
                        return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return defValue;
            }
        }
        #endregion

        #region 指定节点写入指定的键及值(int)。如果已经存在，则替换。如果没有则创建
        /// <summary>   
        /// 指定节点写入指定的键及值(int)。如果已经存在，则替换。如果没有则创建  
        /// </summary>   
        /// <param name="iniPath">INI文件</param>   
        /// <param name="section">段，格式[]</param>   
        /// <param name="key">键</param>   
        /// <param name="value">值(int)</param>   
        /// <returns>操作是否成功</returns> 
        public static bool WriteInteger(string iniPath, string section, string key, int value)
        {
            return WriteString(iniPath, section, key, value.ToString());
        }
        #endregion

        #region 读取INI文件中指定KEY的int值
        /// <summary>   
        /// 读取INI文件中指定KEY的int值
        /// </summary>   
        /// <param name="iniPath">INI文件</param>   
        /// <param name="section">段，格式[]</param>   
        /// <param name="key">键</param>   
        /// <param name="defValue">如果没此KEY所使用的默认值(int)</param>   
        /// <returns>如果读取不成功，则返回默认值(defValue)</returns> 
        public static int ReadInteger(string iniPath, string section, string key, int defValue)
        {
            string intStr = ReadString(iniPath, section, key, defValue.ToString());
            try
            {
                return Convert.ToInt32(intStr);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return defValue;
            }
        }
        #endregion

        #region 指定节点写入指定的键及值(double)。如果已经存在，则替换。如果没有则创建
        /// <summary>   
        /// 指定节点写入指定的键及值(double)。如果已经存在，则替换。如果没有则创建  
        /// </summary>   
        /// <param name="iniPath">INI文件</param>   
        /// <param name="section">段，格式[]</param>   
        /// <param name="key">键</param>   
        /// <param name="value">值(double)</param>   
        /// <returns>操作是否成功</returns> 
        public static bool WriteDouble(string iniPath, string section, string key, double value)
        {
            return WriteString(iniPath, section, key, value.ToString());
        }
        #endregion

        #region 读取INI文件中指定KEY的double值
        /// <summary>   
        /// 读取INI文件中指定KEY的double值
        /// </summary>   
        /// <param name="iniPath">INI文件</param>   
        /// <param name="section">段，格式[]</param>   
        /// <param name="key">键</param>   
        /// <param name="defValue">如果没此KEY所使用的默认值(double)</param>   
        /// <returns>如果读取不成功，则返回默认值(defValue)</returns> 
        public static double ReadDouble(string iniPath, string section, string key, double defValue)
        {
            string intStr = ReadString(iniPath, section, key, defValue.ToString());
            try
            {
                return Convert.ToDouble(intStr);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return defValue;
            }
        }
        #endregion

        #region 指定节点写入指定的键及值(decimal)。如果已经存在，则替换。如果没有则创建
        /// <summary>   
        /// 指定节点写入指定的键及值(decimal)。如果已经存在，则替换。如果没有则创建  
        /// </summary>   
        /// <param name="iniPath">INI文件</param>   
        /// <param name="section">段，格式[]</param>   
        /// <param name="key">键</param>   
        /// <param name="value">值(string)</param>   
        /// <returns>操作是否成功</returns>   
        public static bool WriteDecimal(string iniPath, string section, string key, decimal value)
        {
            if (string.IsNullOrEmpty(section))
            {
                throw new ArgumentException("必须指定节点名称", "section");
            }

            if (string.IsNullOrEmpty(key))
            {
                throw new ArgumentException("必须指定键名称", "key");
            }

            if (string.IsNullOrEmpty(value.ToString()))
            {
                throw new ArgumentException("值不能为null", "value");
            }

            return WritePrivateProfileString(section, key, value.ToString(), iniPath);
        }
        #endregion

        #region 读取INI文件中指定KEY的decimal值
        /// <summary>   
        /// 读取INI文件中指定KEY的decimal值
        /// </summary>   
        /// <param name="iniPath">INI文件</param>   
        /// <param name="section">段，格式[]</param>   
        /// <param name="key">键</param>   
        /// <param name="defValue">如果没此KEY所使用的默认值(decimal)</param>   
        /// <returns>如果读取不成功，则返回默认值(defValue)</returns> 
        public static decimal ReadDecimal(string iniPath, string section, string key, decimal defValue)
        {
            string intStr = ReadString(iniPath, section, key, defValue.ToString());
            try
            {
                return Convert.ToDecimal(intStr);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return defValue;
            }
        }
        #endregion

        #region 指定节点写入指定的键及值(string)。如果已经存在，则替换。如果没有则创建
        /// <summary>   
        /// 指定节点写入指定的键及值(string)。如果已经存在，则替换。如果没有则创建  
        /// </summary>   
        /// <param name="iniPath">INI文件</param>   
        /// <param name="section">段，格式[]</param>   
        /// <param name="key">键</param>   
        /// <param name="value">值(string)</param>   
        /// <returns>操作是否成功</returns>   
        public static bool WriteString(string iniPath, string section, string key, string value)
        {
            if (string.IsNullOrEmpty(section))
            {
                throw new ArgumentException("必须指定节点名称", "section");
            }

            if (string.IsNullOrEmpty(key))
            {
                throw new ArgumentException("必须指定键名称", "key");
            }

            if (value == null)
            {
                throw new ArgumentException("值不能为null", "value");
            }

            return WritePrivateProfileString(section, key, value, iniPath);
        }
        #endregion

        #region 读取INI文件中指定KEY的string值
        /// <summary>   
        /// 读取INI文件中指定KEY的string值   
        /// </summary>   
        /// <param name="iniPath">Ini文件</param>   
        /// <param name="section">段，格式[]</param>   
        /// <param name="key">键名称</param>
        /// <param name="defValue">如果没此KEY所使用的默认值</param>  
        /// <returns>读取到的值</returns>   
        public static string ReadString(string iniPath, string section, string key, string defValue)
        {
            string value = defValue;
            const int SIZE = 1024 * 10;

            if (string.IsNullOrEmpty(section))
            {
                throw new ArgumentException("必须指定节点名称", "section");
            }

            if (string.IsNullOrEmpty(key))
            {
                throw new ArgumentException("必须指定键名称(key)", "key");
            }

            StringBuilder sb = new StringBuilder(SIZE);
            uint bytesReturned = GetPrivateProfileString(section, key, defValue, sb, SIZE, iniPath);

            if (bytesReturned != 0)
            {
                value = sb.ToString();
            }
            sb = null;

            return value;
        }

        //public static string ReadString(string iniPath, string section, string key, string defValue)
        //{
        //    Byte[] Buffer = new Byte[65535];
        //    int bufLen = GetPrivateProfileString(section, key, defValue, Buffer, Buffer.GetUpperBound(0), iniPath);
        //    //必须设定0（系统默认的代码页）的编码方式，否则无法支持中文 
        //    string s = Encoding.GetEncoding(0).GetString(Buffer);
        //    s = s.Substring(0, bufLen);
        //    s = s.Trim();
        //    s = s.Replace("\0", "");
        //    return s;
        //}
        #endregion

        #region 删除指定的节点
        /// <summary>   
        /// 删除指定的节点
        /// </summary>   
        /// <param name="iniPath">INI文件</param>   
        /// <param name="section">段，格式[]</param>   
        /// <returns>操作是否成功</returns>   
        public static bool DeleteSection(string iniPath, string section)
        {
            if (string.IsNullOrEmpty(section))
            {
                throw new ArgumentException("必须指定节点名称", "section");
            }

            return WritePrivateProfileString(section, null, null, iniPath);
        }
        #endregion

        #region 删除指定节点中的所有内容
        /// <summary>   
        /// 删除指定节点中的所有内容   
        /// </summary>   
        /// <param name="iniPath">INI文件</param>   
        /// <param name="section">段，格式[]</param>   
        /// <returns>操作是否成功</returns>   
        public static bool EmptySection(string iniPath, string section)
        {
            if (string.IsNullOrEmpty(section))
            {
                throw new ArgumentException("必须指定节点名称", "section");
            }

            return WritePrivateProfileSection(section, string.Empty, iniPath);
        }
        #endregion

        #region 删除指定节点中的指定的键
        /// <summary>   
        /// 删除指定节点中的指定的键
        /// </summary>   
        /// <param name="iniPath">INI文件</param>   
        /// <param name="section">段，格式[]</param>   
        /// <param name="key">键</param>   
        /// <returns>操作是否成功</returns>   
        public static bool DeleteKey(string iniPath, string section, string key)
        {
            if (string.IsNullOrEmpty(section))
            {
                throw new ArgumentException("必须指定节点名称", "section");
            }

            if (string.IsNullOrEmpty(key))
            {
                throw new ArgumentException("必须指定键名称", "key");
            }

            return WritePrivateProfileString(section, key, null, iniPath);
        }
        #endregion

        #region 判断某个Section下的某个键值是否存在
        /// <summary>
        /// 判断某个Section下的某个键值是否存在 
        /// </summary>
        /// <param name="iniPath">INI文件</param>
        /// <param name="section">段，格式[]</param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static bool KeyValueExist(string iniPath, string section, string key)
        {
            StringCollection keys = new StringCollection();
            ReadSectionKeys(iniPath, section, keys);
            return keys.IndexOf(key) > -1;
        }
        #endregion

        #region 更新INI文件
        /// <summary>
        /// 更新INI文件：Note:对于Win9X，来说需要实现UpdateFile方法将缓冲中的数据写入文件 
        ///              在Win NT, 2000和XP上，都是直接写文件，没有缓冲，所以，无须实现UpdateINIFile 
        ///              执行完对Ini文件的修改之后，应该调用本方法更新缓冲区。 
        /// </summary>
        /// <param name="iniPath">INI文件</param>
        public void UpdateFile(string iniPath)
        {
            WritePrivateProfileString(null, null, null, iniPath);
        }
        #endregion        
        #endregion
        #endregion
    }
}
