using NodeStudio.Core;
using NodeStudio.ViewModels;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace NodeStudio.Views
{
    /// <summary>
    /// MainView.xaml 的交互逻辑
    /// </summary>
    public partial class MainView : UserControl
    {
        private MainVM _mainVM;
        public MainView()
        {
            _mainVM = new MainVM();
            InitializeComponent();
        }

        private void OpenMenu_Click(object sender, RoutedEventArgs e)
        {

        }

        private void SaveMenu_Click(object sender, RoutedEventArgs e)
        {
            _mainVM.SaveSolution();
        }

        private void NewMenu_Click(object sender, RoutedEventArgs e)
        {
            
        }
    }
}
