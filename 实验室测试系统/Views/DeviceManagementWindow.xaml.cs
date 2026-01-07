using System.Windows;
using LabTestSystem.ViewModels;

namespace LabTestSystem.Views
{
    public partial class DeviceManagementWindow : Window
    {
        public DeviceManagementWindow(DeviceManagementViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}
