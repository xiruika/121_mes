using DataSet;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization.Formatters.Binary;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace Enity
{
    public static class IOExtension
    {
        public static T LoadIni<T>(this T param, string filePath, string section, bool UseAttribute = false)
        {
            FileInfo fi = new FileInfo(filePath);
            if (!fi.Directory.Exists)
                return param;

            object obj = param;

            Type type = param.GetType();

            List<MemberInfo> MemberList = new List<MemberInfo>();
            MemberList.AddRange(type.GetFields());
            MemberList.AddRange(type.GetProperties());

            foreach (MemberInfo memberInfo in MemberList)
            {
                try
                {
                    object item = memberInfo is FieldInfo ? ((FieldInfo)memberInfo).GetValue(param) : ((PropertyInfo)memberInfo).GetValue(param);

                    Attribute attr = memberInfo.GetCustomAttribute(typeof(RWFlagAttribute));
                    if (UseAttribute && attr == null)
                        continue;

                    //Type为不是string类型的类或者为结构体的跳过
                    Type memberType = memberInfo is FieldInfo ? ((FieldInfo)memberInfo).FieldType : ((PropertyInfo)memberInfo).PropertyType;
                    if ((memberType.IsClass && memberType != typeof(string)) ||
                        (!memberType.IsPrimitive && !memberType.IsEnum && memberType.IsValueType))
                        continue;

                    if (memberType.IsEnum)
                        item = Convert.ChangeType(item, typeof(int));//没有保存数据前返回的值为字符串，以防报错将枚举转换到数值

                    string str = INIHelper.ReadString(filePath, section, memberInfo.Name, item == null ? "" : item.ToString());
                    if (!string.IsNullOrEmpty(str))
                    {
                        object value;
                        if (memberType.IsEnum)
                            value = Convert.ChangeType(str, typeof(int));
                        else
                            value = Convert.ChangeType(str, memberType);

                        if (memberInfo is FieldInfo)
                            ((FieldInfo)memberInfo).SetValue(obj, value);
                        else
                            ((PropertyInfo)memberInfo).SetValue(obj, value);
                    }
                }
                catch (Exception ex)
                {
                    string FilePath = filePath;
                    string ValidPath = filePath.Replace(Application.StartupPath, "").Replace(Path.GetFileName(filePath), "").Trim('\\');
                    if (ValidPath.IndexOf('\\') > 0)
                    {
                        string FirstPath = ValidPath.Remove(ValidPath.IndexOf('\\'), ValidPath.Length - ValidPath.IndexOf('\\')) + "\\";
                        string LastPath = "\\" + ValidPath.Remove(0, ValidPath.LastIndexOf('\\') + 1) + "\\";
                        FilePath = FirstPath + "..." + LastPath + Path.GetFileName(filePath);
                    }

                    ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                              AlarmInfoDataKit.MSG_LEVEL_ERROR,
                                              FilePath + "读取异常:" + ex.Message,
                                              "INI文件读取扩展方法");
                }
            }

            return (T)obj;
        }

        public static bool SaveIni<T>(this T param, string filePath, string section, bool UseAttribute = false)
        {
            bool ret = true;

            Type type = param.GetType();

            List<MemberInfo> MemberList = new List<MemberInfo>();
            MemberList.AddRange(type.GetFields());
            MemberList.AddRange(type.GetProperties());

            foreach (MemberInfo memberInfo in MemberList)
            {
                try
                {
                    Attribute attr = memberInfo.GetCustomAttribute(typeof(RWFlagAttribute));
                    if (UseAttribute && attr == null)
                        continue;

                    //Type为不是string类型的类或者为结构体的跳过
                    Type memberType = memberInfo is FieldInfo ? ((FieldInfo)memberInfo).FieldType : ((PropertyInfo)memberInfo).PropertyType;
                    if ((memberType.IsClass && memberType != typeof(string)) ||
                        (!memberType.IsPrimitive && !memberType.IsEnum && memberType.IsValueType))
                        continue;

                    object obj = memberInfo is FieldInfo ? ((FieldInfo)memberInfo).GetValue(param) : ((PropertyInfo)memberInfo).GetValue(param);
                    object item;

                    if (memberType.IsEnum)
                        item = Convert.ChangeType(obj, typeof(int));
                    else
                        item = obj;

                    FileInfo fi = new FileInfo(filePath);
                    if (!fi.Directory.Exists)
                        fi.Directory.Create();

                    INIHelper.WriteString(filePath, section, memberInfo.Name, item == null ? "" : item.ToString());
                }
                catch (Exception ex)
                {
                    string FilePath = filePath;
                    string ValidPath = filePath.Replace(Application.StartupPath, "").Replace(Path.GetFileName(filePath), "").Trim('\\');
                    if (ValidPath.IndexOf('\\') > 0)
                    {
                        string FirstPath = ValidPath.Remove(ValidPath.IndexOf('\\'), ValidPath.Length - ValidPath.IndexOf('\\')) + "\\";
                        string LastPath = "\\" + ValidPath.Remove(0, ValidPath.LastIndexOf('\\') + 1) + "\\";
                        FilePath = FirstPath + "..." + LastPath + Path.GetFileName(filePath);
                    }

                    ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                              AlarmInfoDataKit.MSG_LEVEL_ERROR,
                                              FilePath + "读取异常:" + ex.Message,
                                              "INI文件保存扩展方法");

                    ret = false;
                }
            }

            return ret;
        }

        public static T LoadXml<T>(this T param, string filePath)
        {
            try
            {
                FileInfo fi = new FileInfo(filePath);
                if (!fi.Exists)
                    return param;

                XmlSerializer reader = new XmlSerializer(param.GetType());

                using (StreamReader file = new StreamReader(filePath))
                {
                    if (file.BaseStream.Length > 0)
                    {
                        file.BaseStream.Position = 0;

                        T data = (T)reader.Deserialize(file);

                        List<MemberInfo> MemberList = new List<MemberInfo>();
                        MemberList.AddRange(data.GetType().GetFields());
                        MemberList.AddRange(data.GetType().GetProperties());

                        foreach (MemberInfo memberInfo in MemberList)
                        {
                            if (memberInfo is FieldInfo fieldInfo)
                            {
                                if (fieldInfo.GetValue(data) == null)
                                    fieldInfo.SetValue(data, fieldInfo.GetValue(param));
                                else
                                {
                                    if (fieldInfo.FieldType.IsArray)
                                    {
                                        Array paramArr = (Array)fieldInfo.GetValue(param);
                                        Array dataArr = (Array)fieldInfo.GetValue(data);
                                        if (paramArr.Length != dataArr.Length)
                                        {
                                            int ArrMinLength = paramArr.Length;
                                            if (dataArr.Length < ArrMinLength)
                                                ArrMinLength = dataArr.Length;

                                            for (int i = 0; i < ArrMinLength; i++)
                                                paramArr.SetValue(dataArr.GetValue(i), i);

                                            fieldInfo.SetValue(data, paramArr);
                                        }
                                    }
                                }
                            }
                            else if (memberInfo is PropertyInfo propertyInfo)
                            {
                                if (propertyInfo.GetValue(data) == null)
                                    propertyInfo.SetValue(data, propertyInfo.GetValue(param));
                                else
                                {
                                    if (propertyInfo.PropertyType.IsArray)
                                    {
                                        Array paramArr = (Array)propertyInfo.GetValue(param);
                                        Array dataArr = (Array)propertyInfo.GetValue(data);
                                        if (paramArr.Length != dataArr.Length)
                                        {
                                            int ArrMinLength = paramArr.Length;
                                            if (dataArr.Length < ArrMinLength)
                                                ArrMinLength = dataArr.Length;

                                            for (int i = 0; i < ArrMinLength; i++)
                                                paramArr.SetValue(dataArr.GetValue(i), i);

                                            propertyInfo.SetValue(data, paramArr);
                                        }
                                    }
                                }
                            }
                        }

                        param = data;
                    }
                }
            }
            catch (Exception ex)
            {
                string FilePath = filePath;
                string ValidPath = filePath.Replace(Application.StartupPath, "").Replace(Path.GetFileName(filePath), "").Trim('\\');
                if (ValidPath.IndexOf('\\') > 0)
                {
                    string FirstPath = ValidPath.Remove(ValidPath.IndexOf('\\'), ValidPath.Length - ValidPath.IndexOf('\\')) + "\\";
                    string LastPath = "\\" + ValidPath.Remove(0, ValidPath.LastIndexOf('\\') + 1) + "\\";
                    FilePath = FirstPath + "..." + LastPath + Path.GetFileName(filePath);
                }

                ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                          AlarmInfoDataKit.MSG_LEVEL_ERROR,
                                          FilePath + "读取异常:" + ex.Message,
                                          "XML文件读取扩展方法");
            }

            return param;
        }

        public static bool SaveXml<T>(this T param, string filePath)
        {
            bool ret = false;

            try
            {
                XmlSerializer writer = new XmlSerializer(param.GetType());
                XmlSerializerNamespaces ns = new XmlSerializerNamespaces();

                FileInfo fi = new FileInfo(filePath);
                if (!fi.Directory.Exists)
                    fi.Directory.Create();

                //using (FileStream file = File.Create(filePath))
                //{
                //    writer.Serialize(file, param, ns);
                //}

                using (MemoryStream ms = new MemoryStream())
                {
                    writer.Serialize(ms, param, ns);

                    if (ms.Length > 0)
                    {
                        ms.Position = 0;
                        using (FileStream fs = new FileStream(filePath, FileMode.Create))
                        {
                            ms.WriteTo(fs);
                            fs.Flush();
                        }
                    }
                }

                ret = true;
            }
            catch (Exception ex)
            {
                string FilePath = filePath;
                string ValidPath = filePath.Replace(Application.StartupPath, "").Replace(Path.GetFileName(filePath), "").Trim('\\');
                if (ValidPath.IndexOf('\\') > 0)
                {
                    string FirstPath = ValidPath.Remove(ValidPath.IndexOf('\\'), ValidPath.Length - ValidPath.IndexOf('\\')) + "\\";
                    string LastPath = "\\" + ValidPath.Remove(0, ValidPath.LastIndexOf('\\') + 1) + "\\";
                    FilePath = FirstPath + "..." + LastPath + Path.GetFileName(filePath);
                }

                ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                          AlarmInfoDataKit.MSG_LEVEL_ERROR,
                                          FilePath + "读取异常:" + ex.Message,
                                          "XML文件保存扩展方法");
            }

            return ret;
        }

        public static T LoadBinary<T>(this T param, string filePath)
        {
            try
            {
                FileInfo fi = new FileInfo(filePath);
                if (!fi.Exists)
                    return param;

                IFormatter formatter = new BinaryFormatter();

                using (Stream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                {
                    if (stream.Length > 0)   //文件流不能为空
                    {
                        param = (T)formatter.Deserialize(stream);
                    }
                }
            }
            catch (Exception ex)
            {
                string FilePath = filePath;
                string ValidPath = filePath.Replace(Application.StartupPath, "").Replace(Path.GetFileName(filePath), "").Trim('\\');
                if (ValidPath.IndexOf('\\') > 0)
                {
                    string FirstPath = ValidPath.Remove(ValidPath.IndexOf('\\'), ValidPath.Length - ValidPath.IndexOf('\\')) + "\\";
                    string LastPath = "\\" + ValidPath.Remove(0, ValidPath.LastIndexOf('\\') + 1) + "\\";
                    FilePath = FirstPath + "..." + LastPath + Path.GetFileName(filePath);
                }

                ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                          AlarmInfoDataKit.MSG_LEVEL_ERROR,
                                          FilePath + "读取异常:" + ex.Message,
                                          "DAT文件读取扩展方法");
            }

            return param;
        }

        public static bool SaveBinary<T>(this T param, string filePath)
        {
            bool ret = false;

            try
            {
                FileInfo fi = new FileInfo(filePath);
                if (!fi.Directory.Exists)
                    fi.Directory.Create();

                IFormatter formatter = new BinaryFormatter();

                using (MemoryStream ms = new MemoryStream())
                {
                    formatter.Serialize(ms, param);

                    if (ms.Length > 0)
                    {
                        ms.Position = 0;
                        using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                        {
                            ms.WriteTo(fs);
                            //fs.Flush();
                        }
                    }
                }

                ret = true;
            }
            catch (Exception ex)
            {
                string FilePath = filePath;
                string ValidPath = filePath.Replace(Application.StartupPath, "").Replace(Path.GetFileName(filePath), "").Trim('\\');
                if (ValidPath.IndexOf('\\') > 0)
                {
                    string FirstPath = ValidPath.Remove(ValidPath.IndexOf('\\'), ValidPath.Length - ValidPath.IndexOf('\\')) + "\\";
                    string LastPath = "\\" + ValidPath.Remove(0, ValidPath.LastIndexOf('\\') + 1) + "\\";
                    FilePath = FirstPath + "..." + LastPath + Path.GetFileName(filePath);
                }

                ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                          AlarmInfoDataKit.MSG_LEVEL_ERROR,
                                          FilePath + "读取异常:" + ex.Message,
                                          "DAT文件保存扩展方法");
            }

            return ret;
        }

        public static object CloneObj(this object obj)
        {
            if (obj == null)
                throw new NullReferenceException();

            try
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    BinaryFormatter bf = new BinaryFormatter();
                    bf.Serialize(ms, obj);
                    ms.Position = 0;
                    return bf.Deserialize(ms);
                }
            }
            catch (Exception ex)
            {
                ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO | AlarmInfoDataKit.MSG_TYPE_SHOW,
                                          AlarmInfoDataKit.MSG_LEVEL_ERROR,
                                          "克隆参数异常:" + ex.Message,
                                          "克隆参数扩展方法");
            }

            return null;
        }

        public static string ConvertJsonStr<T>(T param)
        {
            string jsonStr = "";

            if (param != null)
                jsonStr = JsonConvert.SerializeObject(param);

            return jsonStr;
        }

        public static string SerializeToString<T>(T obj)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                BinaryFormatter formatter = new BinaryFormatter();
                formatter.Serialize(ms, obj);
                return Convert.ToBase64String(ms.ToArray());
            }
        }

        public static T DeserializeFromString<T>(string base64String)
        {
            byte[] bytes = Convert.FromBase64String(base64String);
            using (MemoryStream ms = new MemoryStream(bytes))
            {
                BinaryFormatter formatter = new BinaryFormatter();
                return (T)formatter.Deserialize(ms);
            }
        }
    }
}
