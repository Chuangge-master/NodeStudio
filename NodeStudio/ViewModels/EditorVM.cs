using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NodeStudio.Core;
using System.Collections.ObjectModel;

namespace NodeStudio.ViewModels
{
    public partial class EditorVM : ObservableObject
    {
        private Solution _solution;
        public string Name { get; set; }

        [ObservableProperty]
        private ObservableCollection<NodeVM> _nodes = [];

        [ObservableProperty]
        private ObservableCollection<ConnectionVM> _connections = [];

        [ObservableProperty]
        private PendingConnectionVM _pendingConnection;

        [RelayCommand]
        // 这个内置了alt+左键触发删除
        private void Disconnect(ConnectorVM connector)
        {
            // 输入只有一个源头, 输出可以有多个目标. 这里设置只能从输入点取消连接
            if (connector.Type == NodeTerminalType.Input)
            {
                var con = Connections.FirstOrDefault(c => c.Target == connector);
                if (con != null)
                {
                    DoDisconnect(con);
                }
            }
        }

        public void Connect(ConnectorVM source, ConnectorVM target)
        {
            // 输入不能连到输出
            if (source.Type != NodeTerminalType.Output || target.Type != NodeTerminalType.Input) return;

            var newConnection = new ConnectionVM(new Link(source.ToNodeTerminal(),target.ToNodeTerminal()));
            //检查是否已存在相同的连接
            if (!ConnectionsContains(newConnection))
            {
                // 检查目标点是否已有连接,如果有就取消掉原来的
                var oldConnection = Connections.FirstOrDefault(c => c.Target == target);
                if (oldConnection != null) 
                {
                    DoDisconnect(oldConnection);
                }

                DoConnection(source, target);
            }
        }
        public EditorVM()
        {

        }
        public EditorVM(Solution solution)
        {
            _solution = solution;
            Name = solution.Name;
            foreach (var node in solution.Nodes)
            {
                Nodes.Add(new NodeVM(node));
            }
            foreach(var link in solution.Links)
            {
                Connections.Add(new ConnectionVM(link));
            }
        }

        public Solution ToSolution()
        {
            if(_solution is null) _solution = new Solution();
            _solution.Name = Name;
            _solution.Nodes.Clear();
            _solution.Links.Clear();
            foreach (var node in Nodes)
            {
                _solution.Nodes.Add(node.ToBaseNode());
            }

            foreach (var c in Connections)
            {
                _solution.Links.Add(c.ToLink());
            }
            return _solution;
        }

        private bool ConnectionsContains(ConnectionVM connection)
        {
            foreach (var item in Connections)
            {
                if (item.Source == connection.Source &&
                    item.Target == connection.Target) return true;
            }
            return false;
        }
        private void DoConnection(ConnectorVM source, ConnectorVM target)
        {
            var newConnection = new ConnectionVM(new Link(source.ToNodeTerminal(), target.ToNodeTerminal()));
            newConnection.Source.IsConnected = true;
            newConnection.Target.IsConnected = true;
            Connections.Add(newConnection);
        }

        private void DoDisconnect(ConnectionVM connection)
        {
            connection.Source.IsConnected = false;
            connection.Target.IsConnected = false;
            Connections.Remove(connection);
        }
    }
}
