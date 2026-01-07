using LabTestSystem.Models;

namespace LabTestSystem.Services
{
    public interface IDeviceService
    {
        Task ConnectAsync(string portName);
        Task DisconnectAsync();
        bool IsConnected { get; }
        
        Task StartTestAsync(int pairId, TestConfig config);
        Task StopTestAsync(int pairId);
        
        event EventHandler<MotorStatus> StatusReceived;
    }

    public class MockDeviceService : IDeviceService
    {
        private bool _isConnected;
        private readonly System.Timers.Timer _statusTimer;
        private readonly Random _random = new Random();

        public bool IsConnected => _isConnected;
        public event EventHandler<MotorStatus>? StatusReceived;

        public MockDeviceService()
        {
            _statusTimer = new System.Timers.Timer(500);
            _statusTimer.Elapsed += (s, e) => SimulateStatus();
        }

        public async Task ConnectAsync(string portName)
        {
            await Task.Delay(500); // Simulate connection delay
            _isConnected = true;
            _statusTimer.Start();
        }

        public async Task DisconnectAsync()
        {
            await Task.Delay(200);
            _isConnected = false;
            _statusTimer.Stop();
        }

        public async Task StartTestAsync(int pairId, TestConfig config)
        {
            if (!_isConnected) return;
            await Task.Delay(100); // Simulate command transmission
            // In a real app, we would send the config to the MCU here.
        }

        public async Task StopTestAsync(int pairId)
        {
            if (!_isConnected) return;
            await Task.Delay(100);
        }

        private void SimulateStatus()
        {
            if (!_isConnected) return;

            // Simulate status for 4 motors
            for (int i = 1; i <= 4; i++)
            {
                StatusReceived?.Invoke(this, new MotorStatus
                {
                    MotorId = i,
                    CurrentSpeed = _random.Next(0, 3000),
                    CurrentCurrent = _random.NextDouble() * 5,
                    Temperature = 25 + _random.NextDouble() * 10,
                    State = "Running"
                });
            }
        }
    }
}
