using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NodeStudio.ViewModels
{
    public partial class PendingConnectionVM : ObservableObject
    {
        //编辑器对象
        private readonly EditorVM _editor;
        //开始 连接端子
        private ConnectorVM _source;

        public PendingConnectionVM(EditorVM editor)
        {
            _editor = editor;
        }
        //记录开始连接端子
        [RelayCommand]
        private void Start(ConnectorVM source)
        {
            _source = source;
        }
        //预连接结束时判断 并进行连接
        [RelayCommand]
        private void Finish(ConnectorVM target)
        {
            if (target != null)
                _editor.Connect(_source, target);
        }
    }
}
