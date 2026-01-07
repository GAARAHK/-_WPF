using LabTestSystem.Core;
using LabTestSystem.Services;

namespace LabTestSystem.ViewModels
{
    public class MotorViewModel : ObservableObject
    {
        private readonly TcpServerService _tcpService;
        private readonly string _clientId;
        private readonly string _deviceId;
        private readonly int _motorId;

        // Status Properties
        private double _voltage;
        private double _current;
        private int _direction;
        private double _temperature;
        private double _speed;
        private bool _isEnabled;
        private int _errorCode;
        private string _hardwareVersion = string.Empty;

        // Control Properties
        private int _targetDirection = 1; // 1: CW, 2: CCW
        private int _targetPWM = 5000;
        private int _targetDuration = 0;
        private int _uploadInterval = 1000;

        public MotorViewModel(TcpServerService tcpService, string clientId, string deviceId, int motorId)
        {
            _tcpService = tcpService;
            _clientId = clientId;
            _deviceId = deviceId;
            _motorId = motorId;

            RunCommand = new RelayCommand(OnRun);
            StopCommand = new RelayCommand(OnStop);
            QueryStatusCommand = new RelayCommand(OnQueryStatus);
            StartUploadCommand = new RelayCommand(OnStartUpload);
            StopUploadCommand = new RelayCommand(OnStopUpload);
        }

        public int MotorId => _motorId;

        public double Voltage
        {
            get => _voltage;
            set => SetProperty(ref _voltage, value);
        }

        public double Current
        {
            get => _current;
            set => SetProperty(ref _current, value);
        }

        public int Direction
        {
            get => _direction;
            set 
            {
                if (SetProperty(ref _direction, value))
                {
                    OnPropertyChanged(nameof(DirectionText));
                }
            }
        }

        public string DirectionText => Direction == 1 ? "CW (正转)" : (Direction == 2 ? "CCW (反转)" : "未知");

        public double Temperature
        {
            get => _temperature;
            set => SetProperty(ref _temperature, value);
        }

        public double Speed
        {
            get => _speed;
            set => SetProperty(ref _speed, value);
        }

        public bool IsEnabled
        {
            get => _isEnabled;
            set => SetProperty(ref _isEnabled, value);
        }

        public int ErrorCode
        {
            get => _errorCode;
            set => SetProperty(ref _errorCode, value);
        }

        public string HardwareVersion
        {
            get => _hardwareVersion;
            set => SetProperty(ref _hardwareVersion, value);
        }

        // Control Properties
        public int TargetDirection
        {
            get => _targetDirection;
            set 
            {
                if (SetProperty(ref _targetDirection, value))
                {
                    OnPropertyChanged(nameof(TargetDirectionIndex));
                }
            }
        }

        public int TargetDirectionIndex
        {
            get => _targetDirection - 1;
            set => TargetDirection = value + 1;
        }

        public int TargetPWM
        {
            get => _targetPWM;
            set => SetProperty(ref _targetPWM, value);
        }

        public int TargetDuration
        {
            get => _targetDuration;
            set => SetProperty(ref _targetDuration, value);
        }

        public int UploadInterval
        {
            get => _uploadInterval;
            set => SetProperty(ref _uploadInterval, value);
        }

        // Commands
        public RelayCommand RunCommand { get; }
        public RelayCommand StopCommand { get; }
        public RelayCommand QueryStatusCommand { get; }
        public RelayCommand StartUploadCommand { get; }
        public RelayCommand StopUploadCommand { get; }

        private async void OnRun(object? obj)
        {
            await _tcpService.MotorRunAsync(_clientId, _deviceId, _motorId, TargetDirection, TargetPWM, TargetDuration);
        }

        private async void OnStop(object? obj)
        {
            await _tcpService.MotorStopAsync(_clientId, _deviceId, _motorId);
        }

        private async void OnQueryStatus(object? obj)
        {
            await _tcpService.MotorStatusQueryAsync(_clientId, _deviceId, _motorId);
        }

        private async void OnStartUpload(object? obj)
        {
            await _tcpService.MotorStatusUploadAsync(_clientId, _deviceId, _motorId, UploadInterval);
        }

        private async void OnStopUpload(object? obj)
        {
            await _tcpService.MotorStatusUploadStopAsync(_clientId, _deviceId, _motorId);
        }
    }
}
