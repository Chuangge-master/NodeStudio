using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace NodeStudio.Core
{
    public abstract class BaseNode
    {
        public string NodeId { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public Point Location { get; set; }
        public List<NodeTerminal> Inputs { get;} = [];
        public List<NodeTerminal> Outputs { get;} = [];

        public abstract void Run();

        /// <summary>
        /// 打开操作窗口
        /// </summary>
        /// <returns></returns>
        public virtual Window? OpenOperationWindown()
        {
            return null;
        }

        /// <summary>
        /// Node初始化，当资源无法直接使用构造函数或者反序列化形式完整加载时使用。
        /// <br/>
        /// 用于派生类自定义一些特殊资源的加载
        /// </summary>
        public virtual void Init() { }

        protected BaseNode()
        {
        }
    }
}
