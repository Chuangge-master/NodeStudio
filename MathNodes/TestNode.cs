using NodeStudio.Core.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NodeStudio.Core
{
    [NodeGroup("Test")]
    [NodeMeta("Test", "测试1")]
    public class TestNode : BaseNode
    {
        public string Text { get; set; } = string.Empty;
        public override void Run()
        {
            Text = "aaa";
        }
        public TestNode()
        {

        }
    }
    [NodeMeta("A", "测试2")]
    public class ANode : BaseNode
    {
        public string A { get; set; } = string.Empty;
        public override void Run()
        {
            A = "A";
        }
        public ANode() { }
    }
}
