using System.Windows;
using LabTestSystem.ViewModels;
using Wpf.Ui.Controls;

namespace LabTestSystem.Views
{
    public partial class DeviceManagementWindow : FluentWindow
    {
        public DeviceManagementWindow(DeviceManagementViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}
