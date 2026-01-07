using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using LabTestSystem.Core;
using LabTestSystem.Models;
using LabTestSystem.Services;

namespace LabTestSystem.ViewModels
{
    public class MotorPairViewModel : ObservableObject
    {
        private readonly IDeviceService _deviceService;
        private readonly int _pairId; // 1 or 2
        private readonly int _mainMotorId;
        private readonly int _loadMotorId;

        private TestConfig _config;
        private bool _isRunning;
        private string _statusMessage = "Ready";

        // Status for Main Motor
        private double _mainSpeed;
        private double _mainCurrent;
        private double _mainTemp;

        // Status for Load Motor
        private double _loadSpeed; // Usually 0 or same as main if coupled
        private double _loadCurrent; // PWM related
        private double _loadTemp;

        public MotorPairViewModel(int pairId, IDeviceService deviceService)
        {
            _pairId = pairId;
            _deviceService = deviceService;
            
            // Define motor IDs based on pair ID
            if (_pairId == 1) { _mainMotorId = 1; _loadMotorId = 2; }
            else { _mainMotorId = 3; _loadMotorId = 4; }

            Config = new TestConfig();
            StartCommand = new RelayCommand(OnStart, CanStart);
            StopCommand = new RelayCommand(OnStop, CanStop);

            _deviceService.StatusReceived += OnStatusReceived;
        }

        public string Title => $"Motor Pair {_pairId} (Main: #{_mainMotorId}, Load: #{_loadMotorId})";

        public TestConfig Config
        {
            get => _config;
            set => SetProperty(ref _config, value);
        }

        public bool IsRunning
        {
            get => _isRunning;
            set
            {
                if (SetProperty(ref _isRunning, value))
                {
                    StatusMessage = value ? "Running..." : "Stopped";
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        // Main Motor Properties
        public double MainSpeed { get => _mainSpeed; set => SetProperty(ref _mainSpeed, value); }
        public double MainCurrent { get => _mainCurrent; set => SetProperty(ref _mainCurrent, value); }
        public double MainTemp { get => _mainTemp; set => SetProperty(ref _mainTemp, value); }

        // Load Motor Properties
        public double LoadSpeed { get => _loadSpeed; set => SetProperty(ref _loadSpeed, value); }
        public double LoadCurrent { get => _loadCurrent; set => SetProperty(ref _loadCurrent, value); }
        public double LoadTemp { get => _loadTemp; set => SetProperty(ref _loadTemp, value); }

        public RelayCommand StartCommand { get; }
        public RelayCommand StopCommand { get; }

        private bool CanStart(object? arg) => !IsRunning && _deviceService.IsConnected;
        private bool CanStop(object? arg) => IsRunning && _deviceService.IsConnected;

        private async void OnStart(object? obj)
        {
            try
            {
                IsRunning = true;
                await _deviceService.StartTestAsync(_pairId, Config);
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error: {ex.Message}";
                IsRunning = false;
            }
        }

        private async void OnStop(object? obj)
        {
            try
            {
                await _deviceService.StopTestAsync(_pairId);
                IsRunning = false;
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error stopping: {ex.Message}";
            }
        }

        private void OnStatusReceived(object? sender, MotorStatus status)
        {
            // Update UI on UI thread
            Application.Current.Dispatcher.Invoke(() =>
            {
                if (status.MotorId == _mainMotorId)
                {
                    MainSpeed = status.CurrentSpeed;
                    MainCurrent = status.CurrentCurrent;
                    MainTemp = status.Temperature;
                }
                else if (status.MotorId == _loadMotorId)
                {
                    LoadSpeed = status.CurrentSpeed;
                    LoadCurrent = status.CurrentCurrent;
                    LoadTemp = status.Temperature;
                }
            });
        }
    }
}
