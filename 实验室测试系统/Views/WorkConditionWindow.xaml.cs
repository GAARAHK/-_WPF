using System.Windows;
using LabTestSystem.ViewModels;

namespace LabTestSystem.Views
{
    public partial class WorkConditionWindow : Window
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
