using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Newtonsoft.Json;
using NodeStudio.Core;

namespace NodeStudio.ViewModels
{
    public partial class MainVM : ObservableObject
    {
        

        [ObservableProperty]
        private EditorVM _editor;

        [ObservableProperty]
        private string _currentSolution = string.Empty;

        public MainVM()
        {
            // 加载系统设置
            SolutionManager.Instance.Init();
        }
        
        public void SaveSolution()
        {
            SolutionManager.Instance.SaveSolution();
        }

    }
}
