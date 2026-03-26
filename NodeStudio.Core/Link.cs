using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NodeStudio.Core
{
    public class Link
    {
        public NodeTerminal? Source { get; set; }
        public NodeTerminal? Target { get; set; }

        public Link() { }
        public Link(NodeTerminal source, NodeTerminal target) 
        {
            Source = source;
            Target = target;
        }
    }
}
