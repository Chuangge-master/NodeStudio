using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Specialized;
using NodeStudio.Core;

namespace NodeStudio.ViewModels
{
    public partial class NodeVM : ObservableObject
    {
        private BaseNode _node;

        public string Id { get; }

        [ObservableProperty]
        private string _title;

        [ObservableProperty]
        private Point _location;

        public ObservableCollection<ConnectorVM> Inputs { get;} = [];
        public ObservableCollection<ConnectorVM> Outputs { get;} = [];

        /// <summary>
        /// 添加Input终端，如果存在相同名称的终端就不加入
        /// </summary>
        /// <param name="connector"></param>
        public void AddInput(ConnectorVM connector)
        {
            // 已存在相同名称的终端就不加入
            if (Inputs.FirstOrDefault(c => c.Title == connector.Title) != null) return;
            connector.Type = NodeTerminalType.Input;
            Inputs.Add(connector);
        }
        /// <summary>
        /// 添加Output终端，如果存在相同名称的终端就不加入
        /// </summary>
        /// <param name="connector"></param>
        public void AddOutput(ConnectorVM connector)
        {
            // 已存在相同名称的终端就不加入
            if (Outputs.FirstOrDefault(c => c.Title == connector.Title) != null) return;
            connector.Type = NodeTerminalType.Output; 
            Outputs.Add(connector);
        }

        public NodeVM(BaseNode node)
        {
            _node = node;
            Id = node.NodeId;
            Title = node.Name;
            Location = node.Location;
            Inputs = [];
            Outputs = [];
            foreach(var terminal in node.Inputs)
            {
                Inputs.Add(new ConnectorVM(terminal));
            }
            foreach(var terminal in node.Outputs)
            {
                Outputs.Add(new ConnectorVM(terminal));
            }

        }
        public BaseNode ToBaseNode()
        {
            _node.Name = Title;
            _node.Location = Location;
            _node.Inputs.Clear();
            _node.Outputs.Clear();
            foreach (var c in Inputs)
            {
                _node.Inputs.Add(c.ToNodeTerminal());
            }
            foreach (var c in Outputs)
            {
                _node.Outputs.Add(c.ToNodeTerminal());
            }
            return _node;
        }
    }
}
