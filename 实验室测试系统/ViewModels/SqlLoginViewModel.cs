using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Media;
using LabTestSystem.Core;
using LabTestSystem.Services;

namespace LabTestSystem.ViewModels
{
    public class DbConfig
    {
        public string ServerIp { get; set; } = "localhost";
        public string DatabaseName { get; set; } = "MotorTestDB";
        public string Username { get; set; } = "sa";
        public string Password { get; set; } = "";
    }

    public class SqlLoginViewModel : ObservableObject
    {
        private readonly DatabaseService _databaseService;
        private string _serverIp = "localhost";
        private string _databaseName = "MotorTestDB";
        private string _username = "sa";
        private string _password = "";
        private string _statusMessage = "";
        private Brush _statusColor = Brushes.Black;
        private bool _isConnected;
        private const string ConfigFileName = "db_connection.json";

        public SqlLoginViewModel()
        {
            _databaseService = new DatabaseService();
            TestConnectionCommand = new RelayCommand(OnTestConnection, CanExecuteConnection);
            ConnectCommand = new RelayCommand(OnConnect, CanExecuteConnection);
            
            LoadConfig();
        }

        public string ServerIp
        {
            get => _serverIp;
            set => SetProperty(ref _serverIp, value);
        }

        public string DatabaseName
        {
            get => _databaseName;
            set => SetProperty(ref _databaseName, value);
        }

        public string Username
        {
            get => _username;
            set => SetProperty(ref _username, value);
        }

        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public Brush StatusColor
        {
            get => _statusColor;
            set => SetProperty(ref _statusColor, value);
        }

        public bool IsConnected
        {
            get => _isConnected;
            private set => SetProperty(ref _isConnected, value);
        }

        public string? ConnectionString { get; private set; }

        public RelayCommand TestConnectionCommand { get; }
        public RelayCommand ConnectCommand { get; }

        private bool CanExecuteConnection(object? arg)
        {
            return !string.IsNullOrWhiteSpace(ServerIp) &&
                   !string.IsNullOrWhiteSpace(DatabaseName) &&
                   !string.IsNullOrWhiteSpace(Username);
        }

        private async void OnTestConnection(object? obj)
        {
            StatusMessage = "Testing connection...";
            StatusColor = Brushes.Blue;

            try
            {
                var success = await _databaseService.TestConnectionAsync(ServerIp, DatabaseName, Username, Password);
                
                if (success)
                {
                    StatusMessage = "Connection successful!";
                    StatusColor = Brushes.Green;
                }
                else
                {
                    StatusMessage = "Connection failed!";
                    StatusColor = Brushes.Red;
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Connection error: {ex.Message}";
                StatusColor = Brushes.Red;
            }
        }

        private async void OnConnect(object? obj)
        {
            StatusMessage = "Connecting...";
            StatusColor = Brushes.Blue;

            try
            {
                var success = await _databaseService.TestConnectionAsync(ServerIp, DatabaseName, Username, Password);
                
                if (success)
                {
                    await _databaseService.InitializeDatabaseAsync();
                    ConnectionString = _databaseService.GetConnectionString();
                    IsConnected = true;
                    StatusMessage = "Connected and database initialized!";
                    StatusColor = Brushes.Green;

                    SaveConfig();

                    if (Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.DataContext == this) is Window window)
                    {
                        window.DialogResult = true;
                        window.Close();
                    }
                }
                else
                {
                    StatusMessage = "Connection failed!";
                    StatusColor = Brushes.Red;
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Connection error: {ex.Message}";
                StatusColor = Brushes.Red;
            }
        }

        private void LoadConfig()
        {
            try
            {
                if (File.Exists(ConfigFileName))
                {
                    var json = File.ReadAllText(ConfigFileName);
                    var config = JsonSerializer.Deserialize<DbConfig>(json);
                    if (config != null)
                    {
                        ServerIp = config.ServerIp;
                        DatabaseName = config.DatabaseName;
                        Username = config.Username;
                        Password = config.Password;
                    }
                }
            }
            catch
            {
                // Ignore load errors
            }
        }

        private void SaveConfig()
        {
            try
            {
                var config = new DbConfig
                {
                    ServerIp = ServerIp,
                    DatabaseName = DatabaseName,
                    Username = Username,
                    Password = Password
                };
                var json = JsonSerializer.Serialize(config);
                File.WriteAllText(ConfigFileName, json);
            }
            catch
            {
                // Ignore save errors
            }
        }
    }
}
