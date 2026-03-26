using CommunityToolkit.Mvvm.ComponentModel;
using NodeStudio.Core;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NodeStudio.ViewModels
{
    public partial class ConnectionVM : ObservableObject
    {
        private Link _link;

        [ObservableProperty]
        private ConnectorVM? _source;

        [ObservableProperty]
        private ConnectorVM? _target;

        public ConnectionVM(Link link)
        {
            _link = link;
            if(link.Source != null) _source = new ConnectorVM(link.Source);
            if (link.Target != null) _target = new ConnectorVM(link.Target);
        }
        public Link ToLink()
        {
            _link.Source = _source?.ToNodeTerminal();
            _link.Target = _target?.ToNodeTerminal();
            return _link;
        }
    }
}
