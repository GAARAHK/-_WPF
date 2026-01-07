using System.Windows;
using LabTestSystem.ViewModels;
using Wpf.Ui.Controls;

namespace LabTestSystem.Views
{
    public partial class SqlLoginWindow : FluentWindow
    {
        private readonly SqlLoginViewModel _viewModel;

        public SqlLoginWindow()
        {
            InitializeComponent();
            _viewModel = new SqlLoginViewModel();
            DataContext = _viewModel;
        }

        public bool IsConnected => _viewModel.IsConnected;
        public string? ConnectionString => _viewModel.ConnectionString;

        private void TxtPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (sender is PasswordBox passwordBox)
            {
                _viewModel.Password = passwordBox.Password;
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
