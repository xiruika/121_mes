using DataSet;
using Enity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ComModule
{
    public class ComFactory
    {
        public static List<Type> EnumEndPortAssembly()
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            return assembly.ExportedTypes.Where(x => x.BaseType == typeof(EndPort)).ToList();
        }

        public static List<Type> EnumComUnitAssembly()
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            return assembly.ExportedTypes.Where(x => x.BaseType == typeof(ComUnit)).ToList();
        }

        public static EndPort CreateEndPort(EEndPortType portType, string portName)
        {
            try
            {
                List<Type> list = EnumEndPortAssembly();

                foreach (Type item in list)
                {
                    Attribute attribute = item.GetCustomAttribute(typeof(EndportTypeAttribute));
                    if (attribute is EndportTypeAttribute attr)
                    {
                        if (attr.PortType == portType)
                        {
                            ConstructorInfo constructorInfo = item.GetConstructor(new Type[] { typeof(string) });
                            if (constructorInfo != null)
                            {
                                return (EndPort)Activator.CreateInstance(item, portName);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                          AlarmInfoDataKit.MSG_LEVEL_ALARM,
                                          "创建端口异常：" + ex.Message, "通讯模块");
            }

            return null;
        }

        public static EndPort CreateComUnit(int uintOrder, string unitName = null)
        {
            try
            {
                List<Type> list = EnumComUnitAssembly();

                foreach (Type item in list)
                {
                    Attribute attribute = item.GetCustomAttribute(typeof(ComUnitAttribute));
                    if (attribute is ComUnitAttribute attr)
                    {
                        if (attr.Order == uintOrder)
                        {
                            ConstructorInfo constructorInfo = null;
                            if (string.IsNullOrEmpty(unitName))
                            {
                                constructorInfo = item.GetConstructor(new Type[] { });
                                if (constructorInfo != null)
                                    return (EndPort)Activator.CreateInstance(item);
                            }
                            else
                            {
                                constructorInfo = item.GetConstructor(new Type[] { typeof(string) });
                                if (constructorInfo != null)
                                    constructorInfo = item.GetConstructor(new Type[] { });
                                return (EndPort)Activator.CreateInstance(item, unitName);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                          AlarmInfoDataKit.MSG_LEVEL_ALARM,
                                          "创建通讯单元异常：" + ex.Message, "通讯模块");
            }

            return null;
        }
    }
}
