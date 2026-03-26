using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NodeStudio.Core;

namespace NodeStudio.ViewModels
{
    public partial class ConnectorVM : ObservableObject
    {
        private NodeTerminal _terminal;
        public string NodeId { get; set; }
        [ObservableProperty]
        private string _title;

        [ObservableProperty]
        private Point _anchor;

        [ObservableProperty]
        private bool _isConnected;

        [ObservableProperty]
        private NodeTerminalType _type;

        [ObservableProperty]
        private IDataValue _data;
        
        public ConnectorVM(NodeTerminal terminal)
        {
            _terminal = terminal;
            NodeId = terminal.NodeId;
            Title = terminal.Name;
            Type = terminal.Type;
            Data = terminal.Data;
        }
        public NodeTerminal ToNodeTerminal()
        {
            _terminal.NodeId = NodeId;
            _terminal.Name = Title;
            _terminal.Type = Type;
            _terminal.Data = Data;
            return _terminal;
        }
    }
}
