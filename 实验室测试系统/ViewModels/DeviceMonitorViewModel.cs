using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Text.Json;
using LabTestSystem.Core;
using LabTestSystem.Models;
using LabTestSystem.Services;

namespace LabTestSystem.ViewModels
{
    public class DeviceMonitorViewModel : ObservableObject, IDisposable
    {
        private readonly TcpServerService _tcpService;
        private readonly ClientInfo _clientInfo;
        private const string ConfigFileName = "work_conditions.json";

        public DeviceMonitorViewModel(TcpServerService tcpService, ClientInfo clientInfo)
        {
            _tcpService = tcpService;
            _clientInfo = clientInfo;

            Motors = new ObservableCollection<MotorViewModel>();
            // Initialize 4 motors
            string deviceId = _clientInfo.DeviceId ?? "Unknown";
            for (int i = 1; i <= 4; i++)
            {
                Motors.Add(new MotorViewModel(_tcpService, _clientInfo.ClientId, deviceId, i));
            }

            _tcpService.DeviceStatusReceived += OnDeviceStatusReceived;
            
            SendWorkConditionCommand = new RelayCommand(OnSendWorkCondition, o => SelectedPreset != null);
            LoadPresets();
        }

        public string Title => $"Éè±¸¼à¿Ø - {_clientInfo.DeviceId ?? "Unknown"} ({_clientInfo.IpAddress})";

        public ObservableCollection<MotorViewModel> Motors { get; }
        
        public ObservableCollection<WorkConditionPreset> Presets { get; } = new();

        private WorkConditionPreset? _selectedPreset;
        public WorkConditionPreset? SelectedPreset
        {
            get => _selectedPreset;
            set => SetProperty(ref _selectedPreset, value);
        }

        public ObservableCollection<string> TargetOptions { get; } = new ObservableCollection<string>
        {
            "Motor 1", "Motor 2", "Motor 3", "Motor 4", "Pair 1 (M1+M2)", "Pair 2 (M3+M4)"
        };

        private string _selectedTarget = "Motor 1";
        public string SelectedTarget
        {
            get => _selectedTarget;
            set => SetProperty(ref _selectedTarget, value);
        }

        public RelayCommand SendWorkConditionCommand { get; }

        private void LoadPresets()
        {
            if (File.Exists(ConfigFileName))
            {
                try
                {
                    var json = File.ReadAllText(ConfigFileName);
                    var presets = JsonSerializer.Deserialize<ObservableCollection<WorkConditionPreset>>(json);
                    if (presets != null)
                    {
                        Presets.Clear();
                        foreach (var p in presets) Presets.Add(p);
                    }
                }
                catch
                {
                    // Ignore errors
                }
            }
            
            if (Presets.Count > 0)
                SelectedPreset = Presets[0];
        }

        private async void OnSendWorkCondition(object? obj)
        {
            if (SelectedPreset == null) return;

            try 
            {
                string command = "";
                int motorId = 1;
                int pairId = 1;
                bool isPairTarget = SelectedTarget.Contains("Pair");
                
                if (SelectedTarget.Contains("Motor 1")) motorId = 1;
                else if (SelectedTarget.Contains("Motor 2")) motorId = 2;
                else if (SelectedTarget.Contains("Motor 3")) motorId = 3;
                else if (SelectedTarget.Contains("Motor 4")) motorId = 4;
                
                if (SelectedTarget.Contains("Pair 1")) pairId = 1;
                else if (SelectedTarget.Contains("Pair 2")) pairId = 2;

                if (SelectedPreset.Type == WorkConditionType.MotorCustom)
                {
                    if (isPairTarget)
                    {
                         System.Windows.MessageBox.Show("Please select a single motor for Motor Custom mode.", "Invalid Target");
                         return;
                    }
                    
                    var config = SelectedPreset.MotorCustomConfig;
                    var sb = new StringBuilder();
                    sb.Append($"AT+MotorRunCustom={_clientInfo.DeviceId},{motorId},{config.TotalCycleTime},{config.RepeatCount},{config.Phases.Count}");
                    foreach(var phase in config.Phases)
                    {
                        sb.Append($",{phase.StartTime},{phase.State},{phase.PWM}");
                    }
                    command = sb.ToString();
                }
                else if (SelectedPreset.Type == WorkConditionType.MotorPairCustom)
                {
                    if (!isPairTarget)
                    {
                         System.Windows.MessageBox.Show("Please select a motor pair for Motor Pair Custom mode.", "Invalid Target");
                         return;
                    }

                    var config = SelectedPreset.MotorPairCustomConfig;
                    var sb = new StringBuilder();
                    sb.Append($"AT+MotorPairRunCustom={_clientInfo.DeviceId},{pairId},{config.TotalCycleTime},{config.RepeatCount},{config.Phases.Count}");
                    foreach(var phase in config.Phases)
                    {
                        sb.Append($",{phase.StartTime},{phase.MainMotorDirection},{phase.MainMotorPWM},{phase.LoadMotorPWM},{phase.LoadDelay}");
                    }
                    command = sb.ToString();
                }

                if (!string.IsNullOrEmpty(command))
                {
                    await _tcpService.SendCommandAsync(_clientInfo.ClientId, command);
                    System.Windows.MessageBox.Show($"Command sent to {SelectedTarget}", "Success");
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error: {ex.Message}", "Error");
            }
        }

        private void OnDeviceStatusReceived(object? sender, DeviceMotorStatus status)
        {
            // Check if this status belongs to this device
            if (status.DeviceId == _clientInfo.DeviceId)
            {
                var motor = Motors.FirstOrDefault(m => m.MotorId == status.MotorId);
                if (motor != null)
                {
                    System.Windows.Application.Current.Dispatcher.Invoke(() =>
                    {
                        motor.Voltage = status.Voltage;
                        motor.Current = status.Current;
                        motor.Direction = status.Direction;
                        motor.Temperature = status.Temperature;
                        motor.Speed = status.Speed;
                        motor.IsEnabled = status.IsEnabled;
                        motor.ErrorCode = status.ErrorCode;
                        motor.HardwareVersion = status.HardwareVersion;
                    });
                }
            }
        }

        public void Dispose()
        {
            _tcpService.DeviceStatusReceived -= OnDeviceStatusReceived;
        }
    }
}
