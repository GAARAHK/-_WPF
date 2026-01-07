using System.Collections.ObjectModel;
using System.Windows;
using LabTestSystem.Core;
using LabTestSystem.Models;
using LabTestSystem.Services;

namespace LabTestSystem.ViewModels
{
    public class DataQueryViewModel : ObservableObject
    {
        private readonly DatabaseService _databaseService;
        private string _deviceId = "";
        private DateTime _startTime = DateTime.Today;
        private DateTime _endTime = DateTime.Today.AddDays(1).AddSeconds(-1);
        private MotorRealtimeLog? _selectedLog;
        private bool _isQuerying;

        public DataQueryViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            Logs = new ObservableCollection<MotorRealtimeLog>();
            QueryCommand = new RelayCommand(OnQuery, o => !_isQuerying);
            ExportCommand = new RelayCommand(OnExport, o => Logs.Count > 0);
        }

        public ObservableCollection<MotorRealtimeLog> Logs { get; }

        public string DeviceId
        {
            get => _deviceId;
            set => SetProperty(ref _deviceId, value);
        }

        public DateTime StartTime
        {
            get => _startTime;
            set => SetProperty(ref _startTime, value);
        }

        public DateTime EndTime
        {
            get => _endTime;
            set => SetProperty(ref _endTime, value);
        }

        public MotorRealtimeLog? SelectedLog
        {
            get => _selectedLog;
            set => SetProperty(ref _selectedLog, value);
        }

        public bool IsQuerying
        {
            get => _isQuerying;
            set => SetProperty(ref _isQuerying, value);
        }

        public RelayCommand QueryCommand { get; }
        public RelayCommand ExportCommand { get; }

        private async void OnQuery(object? obj)
        {
            IsQuerying = true;
            try
            {
                Logs.Clear();
                var results = await _databaseService.GetRealtimeLogsAsync(
                    string.IsNullOrWhiteSpace(DeviceId) ? null : DeviceId, 
                    StartTime, 
                    EndTime);
                
                foreach (var log in results)
                {
                    Logs.Add(log);
                }
                
                if (Logs.Count == 0)
                {
                    MessageBox.Show("No records found.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Query failed: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsQuerying = false;
            }
        }

        private void OnExport(object? obj)
        {
            // Simple CSV export
            try
            {
                var dialog = new Microsoft.Win32.SaveFileDialog
                {
                    FileName = $"MotorLogs_{DateTime.Now:yyyyMMddHHmmss}.csv",
                    Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*"
                };

                if (dialog.ShowDialog() == true)
                {
                    using (var writer = new System.IO.StreamWriter(dialog.FileName))
                    {
                        writer.WriteLine("Time,DeviceId,MotorId,Voltage(mV),Current(mA),Speed(rpm),Temp(C),Direction,ErrorCode,IsEnabled");
                        foreach (var log in Logs)
                        {
                            writer.WriteLine($"{log.LogTime:yyyy-MM-dd HH:mm:ss.fff},{log.DeviceId},{log.MotorId},{log.Voltage},{log.Current},{log.Speed},{log.Temperature},{log.Direction},{log.ErrorCode},{log.IsEnabled}");
                        }
                    }
                    MessageBox.Show("Export successful!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Export failed: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
