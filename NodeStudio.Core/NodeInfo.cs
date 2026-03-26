using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NodeStudio.Core
{
    public class NodeInfo(Type type, string node_name, string node_description)
    {
        public Type NodeType { get; set; } = type;
        public string NodeName { get; set; } = node_name;
        public string NodeDescription { get; set; } = node_description;
    }
}
