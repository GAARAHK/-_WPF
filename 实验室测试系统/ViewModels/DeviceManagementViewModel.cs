using System.Collections.ObjectModel;
using LabTestSystem.Core;
using LabTestSystem.Services;

namespace LabTestSystem.ViewModels
{
    public class DeviceManagementViewModel : ObservableObject
    {
        private readonly TcpServerService _tcpService;
        private ClientInfo? _selectedDevice;
        private string _newDeviceId = "";
        private string _customCommand = "";
        private string _statusMessage = "";

        public DeviceManagementViewModel(TcpServerService tcpService)
        {
            _tcpService = tcpService;
            ConnectedDevices = new ObservableCollection<ClientInfo>();

            SetDeviceIdCommand = new RelayCommand(OnSetDeviceId, CanExecuteDeviceCommand);
            SendCommandCommand = new RelayCommand(OnSendCommand, CanExecuteDeviceCommand);
            QueryDeviceIdCommand = new RelayCommand(OnQueryDeviceId, CanExecuteDeviceCommand);
            BroadcastCommand = new RelayCommand(OnBroadcast, o => !string.IsNullOrWhiteSpace(CustomCommand));
            RefreshCommand = new RelayCommand(OnRefresh);

            LoadDevices();
        }

        public ObservableCollection<ClientInfo> ConnectedDevices { get; }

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
            set => SetProperty(ref _statusMessage, value);
        }

        public RelayCommand SetDeviceIdCommand { get; }
        public RelayCommand SendCommandCommand { get; }
        public RelayCommand QueryDeviceIdCommand { get; }
        public RelayCommand BroadcastCommand { get; }
        public RelayCommand RefreshCommand { get; }

        private bool CanExecuteDeviceCommand(object? arg)
        {
            return SelectedDevice != null;
        }

        private async void OnSetDeviceId(object? obj)
        {
            if (SelectedDevice == null || string.IsNullOrWhiteSpace(NewDeviceId))
                return;

            try
            {
                await _tcpService.SetDeviceIdAsync(SelectedDevice.ClientId, NewDeviceId);
                StatusMessage = $"Device ID set command sent to {SelectedDevice.ClientId}";
                
                await Task.Delay(500);
                LoadDevices();
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error: {ex.Message}";
            }
        }

        private async void OnSendCommand(object? obj)
        {
            if (SelectedDevice == null || string.IsNullOrWhiteSpace(CustomCommand))
                return;

            try
            {
                await _tcpService.SendCommandAsync(SelectedDevice.ClientId, CustomCommand);
                StatusMessage = $"Command sent: {CustomCommand}";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error: {ex.Message}";
            }
        }

        private async void OnQueryDeviceId(object? obj)
        {
            if (SelectedDevice == null)
                return;

            try
            {
                await _tcpService.SendCommandAsync(SelectedDevice.ClientId, "AT+MotorGetDevID");
                StatusMessage = "Device ID query sent";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error: {ex.Message}";
            }
        }

        private async void OnBroadcast(object? obj)
        {
            if (string.IsNullOrWhiteSpace(CustomCommand))
                return;

            try
            {
                await _tcpService.BroadcastCommandAsync(CustomCommand);
                StatusMessage = $"Broadcast sent: {CustomCommand}";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error: {ex.Message}";
            }
        }

        private void OnRefresh(object? obj)
        {
            LoadDevices();
            StatusMessage = "Device list refreshed";
        }

        private void LoadDevices()
        {
            ConnectedDevices.Clear();
            var devices = _tcpService.GetConnectedClients();
            foreach (var device in devices)
            {
                ConnectedDevices.Add(device);
            }
        }
    }
}
