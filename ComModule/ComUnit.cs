using DataSet;
using Enity;
using PLC;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Printing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ComModule
{
    [Serializable]
    public abstract class ComUnit
    {
        [NonSerialized]
        public EndPort EndPort;

        private string _CurName = "未定义";
        [Category("通用设置"), DisplayName("通讯模块名称"), Description("通讯模块的名称标识")]
        public string CurName
        {
            get => _CurName;
            set => _CurName = value;
        }

        private bool _Enable = true;
        [Category("通用设置"), DisplayName("模块使能开关"), Description("为true时，执行对应的读写操作，反之亦反，默认值为true")]
        public bool Enable
        {
            get => _Enable;
            set => _Enable = value;
        }

        public virtual bool Execute()
        {
            return false;
        }

        public virtual bool Write(string result, string[] data)
        {
            return false;
        }

        public virtual bool Read(out object[] value)
        {
            value = null;
            return false;
        }

        public virtual void Setter(int id, params object[] value)
        {

        }

        public virtual void Getter(int id, out object[] value)
        {
            value = null;
        }

        public virtual void RegisterEvent(GeneralEventHandler handler)
        {

        }

        public void InitAddrInfo(EPLCType pclType)
        {
            try
            {
                List<Type> types = AddrInfo.EnumAddrInfoAssembly();

                Type type = this.GetType();
                FieldInfo[] fieldInfos = type.GetFields(BindingFlags.Instance | BindingFlags.NonPublic);
                fieldInfos = fieldInfos.Where(x => x.FieldType == typeof(AddrInfo)).ToArray();

                foreach (FieldInfo fieldInfo in fieldInfos)
                {
                    foreach (var item in types)
                    {
                        Attribute attr = item.GetCustomAttribute(typeof(ComTypeFlagAttribute));
                        if (attr is ComTypeFlagAttribute attribute)
                        {
                            if (attribute.PlcType == pclType)
                            {
                                ConstructorInfo constructorInfo = item.GetConstructor(new Type[] { });
                                if (constructorInfo != null)
                                {
                                    fieldInfo.SetValue(this, Activator.CreateInstance(item));
                                }

                                break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ALogHelper.ReceiveLogData(AlarmInfoDataKit.MSG_TYPE_SAVE | AlarmInfoDataKit.MSG_TYPE_INFO,
                                          AlarmInfoDataKit.MSG_LEVEL_ALARM,
                                          "初始化通讯地址异常：" + ex.Message, _CurName);
            }

        }

        public void OnAlarmCallback(int type, int level, string describe, string source)
        {
            ALogHelper.ReceiveLogData(type, level, describe, source);
        }
    }
}
