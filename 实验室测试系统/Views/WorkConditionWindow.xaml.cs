using System.Windows;
using LabTestSystem.ViewModels;
using Wpf.Ui.Controls;

namespace LabTestSystem.Views
{
    public partial class WorkConditionWindow : FluentWindow
    {
        public WorkConditionWindow(WorkConditionViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
