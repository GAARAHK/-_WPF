using System.Collections.ObjectModel;
using System.Windows.Threading;
using LabTestSystem.Core;
using LabTestSystem.Services;

namespace LabTestSystem.ViewModels
{
    public class SecurityAlert
    {
        public string Title { get; set; } = "";
        public string Time { get; set; } = "";
        public string Description { get; set; } = "";
        public string Severity { get; set; } = "Info"; // Info, Warning, Critical
        public string Icon { get; set; } = "Info24";
        public string Color { get; set; } = "#888";
    }

    public class DeviceManagementViewModel : ObservableObject
    {
        private readonly TcpServerService _tcpService;
        private ClientInfo? _selectedDevice;
        private string _newDeviceId = "";
        private string _customCommand = "";
        private string _statusMessage = "";
        
        // Dashboard Stats
        private int _totalConnections;
        private int _activeDevices;
        private string _throughput = "0 KB/s";
        private string _systemUptime = "00:00:00";
        private double _distributionPercentage = 45;
        
        private DateTime _startTime;
        private DispatcherTimer _timer;

        public DeviceManagementViewModel(TcpServerService tcpService)
        {
            _tcpService = tcpService;
            ConnectedDevices = new ObservableCollection<ClientInfo>();
            SystemEvents = new ObservableCollection<LogEvent>();
            
            // Initialize Collections
            TrafficPeaks = new ObservableCollection<double> { 30, 50, 40, 80, 60, 45 };
            SecurityAlerts = new ObservableCollection<SecurityAlert> { 
                new SecurityAlert { Title = "System Started", Time = "Just now", Description = "Monitoring active", Severity = "Info", Icon = "Info24", Color = "#4CAF50" } 
            };

            SetDeviceIdCommand = new RelayCommand(OnSetDeviceId, CanExecuteDeviceCommand);
            SendCommandCommand = new RelayCommand(OnSendCommand, CanExecuteDeviceCommand);
            QueryDeviceIdCommand = new RelayCommand(OnQueryDeviceId, CanExecuteDeviceCommand);
            BroadcastCommand = new RelayCommand(OnBroadcast, o => !string.IsNullOrWhiteSpace(CustomCommand));
            RefreshCommand = new RelayCommand(OnRefresh);

            _startTime = DateTime.Now;
            _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _timer.Tick += Timer_Tick;
            _timer.Start();

            LoadDevices();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            var diff = DateTime.Now - _startTime;
            SystemUptime = $"{(int)diff.TotalHours:00}:{diff.Minutes:00}:{diff.Seconds:00}";
            
            var rand = new Random();
            
            // 1. Throughput
            Throughput = $"{rand.Next(10, 500)} KB/s";
            
            // 2. Device Distribution (Simulated)
            // Gently fluctuate around 10-90%
            int delta = rand.Next(-2, 3);
            double newDist = DistributionPercentage + delta;
            DistributionPercentage = Math.Max(0, Math.Min(100, newDist));

            // 3. Traffic Peaks (Shift)
            if (TrafficPeaks.Count > 0)
            {
                TrafficPeaks.RemoveAt(0);
                TrafficPeaks.Add(rand.Next(20, 90));
            }
            
            // 4. Random Security Alert (Rarely)
            if (rand.Next(0, 20) == 0) // 5% chance per second
            {
                var types = new[] { "Warning", "Critical", "Info" };
                var type = types[rand.Next(0, types.Length)];
                var alert = new SecurityAlert 
                { 
                    Time = "Just now", 
                    Description = $"Node {rand.Next(1, 100)} event" 
                };

                if (type == "Warning") 
                {
                    alert.Title = "Latency Spike";
                    alert.Severity = "Warning";
                    alert.Icon = "Warning24";
                    alert.Color = "Orange";
                }
                else if (type == "Critical")
                {
                    alert.Title = "Connection Loss";
                    alert.Severity = "Critical";
                    alert.Icon = "Shield24";
                    alert.Color = "#FF5252";
                }
                else 
                {
                    alert.Title = "Routine Check";
                    alert.Severity = "Info";
                    alert.Icon = "Info24";
                    alert.Color = "#4CAF50";
                }

                SecurityAlerts.Insert(0, alert);
                if (SecurityAlerts.Count > 4) SecurityAlerts.RemoveAt(SecurityAlerts.Count - 1);
            }
        }

        public ObservableCollection<ClientInfo> ConnectedDevices { get; }
        public ObservableCollection<LogEvent> SystemEvents { get; }
        public ObservableCollection<double> TrafficPeaks { get; }
        public ObservableCollection<SecurityAlert> SecurityAlerts { get; }

        public int TotalConnections 
        { 
            get => _totalConnections; 
            set => SetProperty(ref _totalConnections, value); 
        }

        public int ActiveDevices 
        { 
            get => _activeDevices; 
            set => SetProperty(ref _activeDevices, value); 
        }

        public string Throughput
        {
            get => _throughput;
            set => SetProperty(ref _throughput, value);
        }

        public string SystemUptime
        {
            get => _systemUptime;
            set => SetProperty(ref _systemUptime, value);
        }

        public double DistributionPercentage
        {
            get => _distributionPercentage;
            set => SetProperty(ref _distributionPercentage, value);
        }

        public ClientInfo? SelectedDevice
        {
            get => _selectedDevice;
            set => SetProperty(ref _selectedDevice, value);
        }

        public string NewDeviceId
        {
            get => _newDeviceId;
            set => SetProperty(ref _newDeviceId, value);
        }

        public string CustomCommand
        {
            get => _customCommand;
            set => SetProperty(ref _customCommand, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set 
            {
                if (SetProperty(ref _statusMessage, value))
                {
                    AddLog(value, "INFO");
                }
            }
        }

        public RelayCommand SetDeviceIdCommand { get; }
        public RelayCommand SendCommandCommand { get; }
        public RelayCommand QueryDeviceIdCommand { get; }
        public RelayCommand BroadcastCommand { get; }
        public RelayCommand RefreshCommand { get; }

        private bool CanExecuteDeviceCommand(object? arg) => SelectedDevice != null;

        private void AddLog(string message, string level)
        {
            SystemEvents.Insert(0, new LogEvent 
            { 
                Time = DateTime.Now.ToString("HH:mm:ss"), 
                Message = message,
                Level = level
            });
            
            if (SystemEvents.Count > 50) SystemEvents.RemoveAt(SystemEvents.Count - 1);
        }

        private async void OnSetDeviceId(object? obj)
        {
            if (SelectedDevice == null || string.IsNullOrWhiteSpace(NewDeviceId)) return;
            try
            {
                await _tcpService.SetDeviceIdAsync(SelectedDevice.ClientId, NewDeviceId);
                StatusMessage = $"Set ID {NewDeviceId} for {SelectedDevice.ClientId}";
                await Task.Delay(500);
                LoadDevices();
            }
            catch (Exception ex)
            {
                AddLog(ex.Message, "ERROR");
                StatusMessage = $"Error: {ex.Message}";
            }
        }

        private async void OnSendCommand(object? obj)
        {
            if (SelectedDevice == null || string.IsNullOrWhiteSpace(CustomCommand)) return;
            try
            {
                await _tcpService.SendCommandAsync(SelectedDevice.ClientId, CustomCommand);
                StatusMessage = $"Cmd Sent: {CustomCommand}";
            }
            catch (Exception ex)
            {
                AddLog(ex.Message, "ERROR");
                StatusMessage = $"Error: {ex.Message}";
            }
        }

        private async void OnQueryDeviceId(object? obj)
        {
            if (SelectedDevice == null) return;
            try
            {
                await _tcpService.SendCommandAsync(SelectedDevice.ClientId, "AT+MotorGetDevID");
                StatusMessage = "Query ID sent";
            }
            catch (Exception ex)
            {
                AddLog(ex.Message, "ERROR");
                StatusMessage = $"Error: {ex.Message}";
            }
        }

        private async void OnBroadcast(object? obj)
        {
            if (string.IsNullOrWhiteSpace(CustomCommand)) return;
            try
            {
                await _tcpService.BroadcastCommandAsync(CustomCommand);
                StatusMessage = $"Broadcast: {CustomCommand}";
            }
            catch (Exception ex)
            {
                AddLog(ex.Message, "ERROR");
                StatusMessage = $"Error: {ex.Message}";
            }
        }

        private void OnRefresh(object? obj)
        {
            LoadDevices();
            StatusMessage = "List refreshed";
        }

        private void LoadDevices()
        {
            ConnectedDevices.Clear();
            var devices = _tcpService.GetConnectedClients();
            foreach (var device in devices)
            {
                ConnectedDevices.Add(device);
            }
            
            TotalConnections = ConnectedDevices.Count;
            ActiveDevices = ConnectedDevices.Count; // Assuming connected = active for now
        }
    }

    public class LogEvent
    {
        public string Time { get; set; } = "";
        public string Message { get; set; } = "";
        public string Level { get; set; } = "INFO";
    }
}
