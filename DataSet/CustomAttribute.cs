using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataSet
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class RWFlagAttribute : Attribute
    {

    }

    [AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
    public class EndportTypeAttribute : Attribute
    {
        public EEndPortType PortType { get; set; }

        public string Description { get; set; }

        public EndportTypeAttribute(EEndPortType type, string description)
        {
            PortType = type;
            Description = description;
        }
    }

    [AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
    public class ComUnitAttribute : Attribute
    {
        public int Order { get; set; }

        public int Category { get; set; }

        public EEndPortType PortType { get; set; }

        public string Description { get; set; }

        public ComUnitAttribute(int uintOrder, EEndPortType unitType, string description)
        {
            Order = uintOrder;
            PortType = unitType;
            Description = description;
            Category = -1;
        }
    }
}
