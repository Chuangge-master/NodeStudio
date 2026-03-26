using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NodeStudio.Core.Attributes
{
    [AttributeUsage(AttributeTargets.Class,AllowMultiple = false,Inherited = false)]
    public class NodeMetaAttribute : Attribute
    {
        public string Name { get; set; }
        public string Description { get; set; }

        public NodeMetaAttribute(string name, string description)
        {
            Name= name;
            Description= description;
        }

    }
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public class NodeGroupAttribute : Attribute
    {
        public string Name { get; set; }

        public NodeGroupAttribute(string name)
        {
            Name = name;
        }

    }

}
