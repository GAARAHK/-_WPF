using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Windows.Threading;
using LabTestSystem.Core;
using LabTestSystem.Models;
using LabTestSystem.Services;
using LabTestSystem.Views;

namespace LabTestSystem.ViewModels
{
    public class MainViewModel : ObservableObject
    {
        private readonly TcpServerService _tcpService;
        private readonly DatabaseService _databaseService;
        private readonly DispatcherTimer _timer;
        private string _portName = "8080";
        private bool _isConnected;
        private bool _isDatabaseConnected;
        private string _statusText = "系统已启动，等待TCP服务器启动...";
        private DateTime _currentTime = DateTime.Now;

        public MainViewModel()
        {
            _tcpService = new TcpServerService(8888);
            _databaseService = new DatabaseService();

            ConnectedClients = new ObservableCollection<ClientInfo>();

            ConnectCommand = new RelayCommand(OnConnect, o => !IsConnected);
            DisconnectCommand = new RelayCommand(OnDisconnect, o => IsConnected);
            ConnectDatabaseCommand = new RelayCommand(OnConnectDatabase);
            ManageDevicesCommand = new RelayCommand(OnManageDevices, o => IsConnected);
            ConfigureWorkConditionCommand = new RelayCommand(OnConfigureWorkCondition);
            OpenDeviceMonitorCommand = new RelayCommand(OnOpenDeviceMonitor);
            SetDeviceIdCommand = new RelayCommand(OnSetDeviceId);
            OpenDataQueryCommand = new RelayCommand(OnOpenDataQuery, o => IsDatabaseConnected);

            _tcpService.ClientConnected += OnClientConnected;
            _tcpService.ClientDisconnected += OnClientDisconnected;
            _tcpService.DeviceStatusReceived += OnDeviceStatusReceived;

            // 启动定时器更新时间和客户端列表
            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            _timer.Tick += Timer_Tick;
            _timer.Start();
        }

        public ObservableCollection<ClientInfo> ConnectedClients { get; }

        public int ConnectedClientsCount => ConnectedClients.Count;

        public string PortName
        {
            get => _portName;
            set => SetProperty(ref _portName, value);
        }

        public bool IsConnected
        {
            get => _isConnected;
            set 
            {
                if (SetProperty(ref _isConnected, value))
                {
                    StatusText = value ? $"TCP服务器正在运行，监听端口 {PortName}" : "TCP服务器已停止";
                    OnPropertyChanged(nameof(ConnectedClientsCount));
                }
            }
        }

        public bool IsDatabaseConnected
        {
            get => _isDatabaseConnected;
            set => SetProperty(ref _isDatabaseConnected, value);
        }

        public string StatusText
        {
            get => _statusText;
            set => SetProperty(ref _statusText, value);
        }

        public DateTime CurrentTime
        {
            get => _currentTime;
            set => SetProperty(ref _currentTime, value);
        }

        public RelayCommand ConnectCommand { get; }
        public RelayCommand DisconnectCommand { get; }
        public RelayCommand ConnectDatabaseCommand { get; }
        public RelayCommand ManageDevicesCommand { get; }
        public RelayCommand ConfigureWorkConditionCommand { get; }
        public RelayCommand OpenDeviceMonitorCommand { get; }
        public RelayCommand SetDeviceIdCommand { get; }
        public RelayCommand OpenDataQueryCommand { get; }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            CurrentTime = DateTime.Now;

            // 更新客户端列表
            if (IsConnected)
            {
                UpdateClientsList();
            }
        }

        private void UpdateClientsList()
        {
            var clients = _tcpService.GetConnectedClients();
            
            // 移除已断开的客户端
            var clientsToRemove = ConnectedClients
                .Where(c => !clients.Any(nc => nc.ClientId == c.ClientId))
                .ToList();
            
            foreach (var client in clientsToRemove)
            {
                ConnectedClients.Remove(client);
            }

            // 添加新连接的客户端
            foreach (var client in clients)
            {
                var existingClient = ConnectedClients.FirstOrDefault(c => c.ClientId == client.ClientId);
                if (existingClient == null)
                {
                    ConnectedClients.Add(client);
                }
                else
                {
                    // 更新现有客户端信息，保留用户输入的NewDeviceId
                    existingClient.DeviceId = client.DeviceId;
                    existingClient.IpAddress = client.IpAddress;
                    existingClient.Port = client.Port;
                    existingClient.ConnectedTime = client.ConnectedTime;
                }
            }

            OnPropertyChanged(nameof(ConnectedClientsCount));
        }

        private void OnClientConnected(object? sender, ClientInfo e)
        {
            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                StatusText = $"客户端已连接: {e.IpAddress}:{e.Port}";
                UpdateClientsList();
            });
        }

        private void OnClientDisconnected(object? sender, string clientId)
        {
            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                var client = ConnectedClients.FirstOrDefault(c => c.ClientId == clientId);
                if (client != null)
                {
                    StatusText = $"客户端已断开: {client.IpAddress}";
                }
                UpdateClientsList();
            });
        }

        private async void OnConnect(object? obj)
        {
            try
            {
                StatusText = "正在启动TCP服务器...";
                await _tcpService.ConnectAsync(PortName);
                IsConnected = true;
                StatusText = $"TCP服务器已启动，监听端口 {PortName}，等待客户端连接...";
            }
            catch (Exception ex)
            {
                StatusText = $"启动服务器失败: {ex.Message}";
                IsConnected = false;
            }
        }

        private async void OnDisconnect(object? obj)
        {
            StatusText = "正在停止TCP服务器...";
            await _tcpService.DisconnectAsync();
            ConnectedClients.Clear();
            IsConnected = false;
            StatusText = "TCP服务器已停止";
        }

        private void OnConnectDatabase(object? obj)
        {
            var loginWindow = new SqlLoginWindow
            {
                Owner = System.Windows.Application.Current.MainWindow
            };

            if (loginWindow.ShowDialog() == true)
            {
                IsDatabaseConnected = true;
                if (loginWindow.ConnectionString != null)
                {
                    _databaseService.SetConnectionString(loginWindow.ConnectionString);
                }
                StatusText = "数据库连接成功";
            }
        }

        private void OnManageDevices(object? obj)
        {
            var deviceManagementVm = new DeviceManagementViewModel(_tcpService);
            var deviceWindow = new DeviceManagementWindow(deviceManagementVm)
            {
                Owner = System.Windows.Application.Current.MainWindow
            };
            deviceWindow.ShowDialog();
        }

        private void OnConfigureWorkCondition(object? obj)
        {
            var workConditionVm = new WorkConditionViewModel(_tcpService);
            var workConditionWindow = new WorkConditionWindow(workConditionVm)
            {
                Owner = System.Windows.Application.Current.MainWindow
            };
            workConditionWindow.ShowDialog();
        }

        private void OnOpenDeviceMonitor(object? obj)
        {
            if (obj is ClientInfo client)
            {
                var vm = new DeviceMonitorViewModel(_tcpService, client);
                var window = new DeviceMonitorWindow
                {
                    DataContext = vm,
                    Owner = System.Windows.Application.Current.MainWindow
                };
                window.Show(); // Non-modal to allow monitoring multiple devices
            }
        }

        private void OnOpenDataQuery(object? obj)
        {
            var vm = new DataQueryViewModel(_databaseService);
            var window = new DataQueryWindow
            {
                DataContext = vm,
                Owner = System.Windows.Application.Current.MainWindow
            };
            window.Show();
        }

        private async void OnDeviceStatusReceived(object? sender, DeviceMotorStatus status)
        {
             if (_databaseService.IsConnected)
             {
                 try
                 {
                     var log = new MotorRealtimeLog
                     {
                         DeviceId = status.DeviceId,
                         MotorId = status.MotorId,
                         LogTime = DateTime.Now,
                         Voltage = status.Voltage,
                         Current = status.Current,
                         Speed = status.Speed,
                         Temperature = status.Temperature,
                         Direction = status.Direction,
                         ErrorCode = status.ErrorCode,
                         IsEnabled = status.IsEnabled
                     };
                     await _databaseService.SaveRealtimeLogAsync(log);
                 }
                 catch
                 {
                     // Suppress save errors to avoid spamming/crashing
                 }
             }
        }

        private async void OnSetDeviceId(object? obj)
        {
            if (obj is ClientInfo client && !string.IsNullOrEmpty(client.NewDeviceId))
            {
                try
                {
                    await _tcpService.SetDeviceIdAsync(client.ClientId, client.NewDeviceId);
                }
                catch (Exception ex)
                {
                    StatusText = $"设置设备ID失败: {ex.Message}";
                }
            }
        }
    }
}

