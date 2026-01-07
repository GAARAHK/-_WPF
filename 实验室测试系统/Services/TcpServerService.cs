using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;
using LabTestSystem.Models;
using LabTestSystem.Core;

namespace LabTestSystem.Services
{
    public class TcpServerService : IDeviceService
    {
        private TcpListener? _tcpListener;
        private bool _isRunning;
        private readonly ConcurrentDictionary<string, ClientConnection> _clients;
        private int _port;
        private readonly CommandParserService _commandParser;

        public bool IsConnected => _isRunning && _clients.Count > 0;
        public event EventHandler<MotorStatus>? StatusReceived;
        public event EventHandler<DeviceMotorStatus>? DeviceStatusReceived;
        public event EventHandler<ClientInfo>? ClientConnected;
        public event EventHandler<string>? ClientDisconnected;

        public TcpServerService(int port = 8888)
        {
            _port = port;
            _clients = new ConcurrentDictionary<string, ClientConnection>();
            _commandParser = new CommandParserService();
        }

        public async Task ConnectAsync(string portName)
        {
            if (_isRunning) return;

            if (int.TryParse(portName, out int port))
            {
                _port = port;
            }
            else
            {
                throw new ArgumentException($"Invalid port number: {portName}");
            }

            try
            {
                _tcpListener = new TcpListener(IPAddress.Any, _port);
                _tcpListener.Start();
                _isRunning = true;

                _ = Task.Run(AcceptClientsAsync);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to start TCP server: {ex.Message}");
            }

            await Task.CompletedTask;
        }

        public async Task DisconnectAsync()
        {
            _isRunning = false;

            foreach (var client in _clients.Values)
            {
                client.Dispose();
            }
            _clients.Clear();

            _tcpListener?.Stop();
            _tcpListener = null;

            await Task.CompletedTask;
        }

        private async Task AcceptClientsAsync()
        {
            while (_isRunning)
            {
                try
                {
                    if (_tcpListener != null)
                    {
                        var tcpClient = await _tcpListener.AcceptTcpClientAsync();
                        var clientId = Guid.NewGuid().ToString();
                        var connection = new ClientConnection(clientId, tcpClient);
                        
                        if (_clients.TryAdd(clientId, connection))
                        {
                            _ = Task.Run(() => HandleClientAsync(connection));
                            
                            var clientInfo = new ClientInfo
                            {
                                ClientId = clientId,
                                IpAddress = ((IPEndPoint)tcpClient.Client.RemoteEndPoint!).Address.ToString(),
                                Port = ((IPEndPoint)tcpClient.Client.RemoteEndPoint!).Port,
                                ConnectedTime = DateTime.Now
                            };
                            ClientConnected?.Invoke(this, clientInfo);

                            await SendCommandAsync(clientId, "AT+MotorSetDevID?");
                        }
                    }
                }
                catch (Exception)
                {
                    if (!_isRunning) break;
                }
            }
        }

        private async Task HandleClientAsync(ClientConnection connection)
        {
            var buffer = new byte[4096];
            var stream = connection.TcpClient.GetStream();

            try
            {
                while (_isRunning && connection.TcpClient.Connected)
                {
                    var bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                    if (bytesRead == 0) break;

                    var data = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    ProcessReceivedData(connection.ClientId, data);
                }
            }
            catch (Exception)
            {
            }
            finally
            {
                if (_clients.TryRemove(connection.ClientId, out _))
                {
                    ClientDisconnected?.Invoke(this, connection.ClientId);
                }
                connection.Dispose();
            }
        }

        private void ProcessReceivedData(string clientId, string data)
        {
            var lines = data.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            
            foreach (var line in lines)
            {
                // Try parse with new format first
                var deviceStatus = _commandParser.ParseStatus(line);
                if (deviceStatus != null)
                {
                    // Update DeviceId if not set
                    if (_clients.TryGetValue(clientId, out var client))
                    {
                        if (string.IsNullOrEmpty(client.DeviceId) && !string.IsNullOrEmpty(deviceStatus.DeviceId))
                        {
                            client.DeviceId = deviceStatus.DeviceId;
                        }
                    }
                    
                    DeviceStatusReceived?.Invoke(this, deviceStatus);
                    continue;
                }

                if (line.StartsWith("STATUS:"))
                {
                    ParseStatusData(clientId, line);
                }
                else if (line.StartsWith("DEVID:"))
                {
                    var devId = line.Substring(6).Trim();
                    if (_clients.TryGetValue(clientId, out var client))
                    {
                        client.DeviceId = devId;
                    }
                }
                else if (line.StartsWith("AT+MotorSetDevID="))
                {
                    var devId = line.Substring("AT+MotorSetDevID=".Length).Trim();
                    if (_clients.TryGetValue(clientId, out var client))
                    {
                        client.DeviceId = devId;
                    }
                }
            }
        }

        private void ParseStatusData(string clientId, string statusLine)
        {
            try
            {
                var parts = statusLine.Substring(7).Split(',');
                if (parts.Length >= 5)
                {
                    var status = new MotorStatus
                    {
                        MotorId = int.Parse(parts[0]),
                        CurrentSpeed = double.Parse(parts[1]),
                        CurrentCurrent = double.Parse(parts[2]),
                        Temperature = double.Parse(parts[3]),
                        State = parts[4]
                    };
                    StatusReceived?.Invoke(this, status);
                }
            }
            catch (Exception)
            {
            }
        }

        public async Task StartTestAsync(int pairId, TestConfig config)
        {
            var command = BuildTestCommand(pairId, config);
            await BroadcastCommandAsync(command);
        }

        public async Task StopTestAsync(int pairId)
        {
            await BroadcastCommandAsync($"AT+MotorStop={pairId}");
        }

        public async Task SendCommandAsync(string clientId, string command)
        {
            if (_clients.TryGetValue(clientId, out var client))
            {
                try
                {
                    var data = Encoding.UTF8.GetBytes(command + "\r\n");
                    await client.TcpClient.GetStream().WriteAsync(data, 0, data.Length);
                }
                catch (Exception)
                {
                }
            }
        }

        public async Task BroadcastCommandAsync(string command)
        {
            var tasks = _clients.Values.Select(client => 
                SendCommandAsync(client.ClientId, command));
            await Task.WhenAll(tasks);
        }

        public async Task SetDeviceIdAsync(string clientId, string deviceId)
        {
            await SendCommandAsync(clientId, $"AT+MotorSetDevID={deviceId}");
        }

        public async Task MotorRunAsync(string clientId, string deviceId, int motorId, int direction, int pwm, int durationUs)
        {
            // AT+MotorRun=设备ID,电机号,方向,PWM值,运行时间(微秒)
            await SendCommandAsync(clientId, $"AT+MotorRun={deviceId},{motorId},{direction},{pwm},{durationUs}");
        }

        public async Task MotorStopAsync(string clientId, string deviceId, int motorId)
        {
            // AT+MotorStop=设备ID,电机号
            await SendCommandAsync(clientId, $"AT+MotorStop={deviceId},{motorId}");
        }

        public async Task MotorStatusQueryAsync(string clientId, string deviceId, int motorId)
        {
            // AT+MotorStatusQuery=设备ID,电机号
            await SendCommandAsync(clientId, $"AT+MotorStatusQuery={deviceId},{motorId}");
        }

        public async Task MotorStatusUploadAsync(string clientId, string deviceId, int motorId, int intervalMs)
        {
            // AT+MotorStatusUpLoad=设备ID,电机号,上报周期(ms)
            await SendCommandAsync(clientId, $"AT+MotorStatusUpLoad={deviceId},{motorId},{intervalMs}");
        }

        public async Task MotorStatusUploadStopAsync(string clientId, string deviceId, int motorId)
        {
            // AT+MotorStatusUpLoadStop=设备ID,电机号
            await SendCommandAsync(clientId, $"AT+MotorStatusUpLoadStop={deviceId},{motorId}");
        }

        private string BuildTestCommand(int pairId, TestConfig config)
        {
            var mainMotorId = pairId * 2 - 1;
            var loadMotorId = pairId * 2;

            var sb = new StringBuilder();
            sb.Append($"AT+MotorRunCycle=");
            sb.Append($"{mainMotorId},");
            sb.Append($"{config.TargetSpeed},");
            sb.Append($"{config.ForwardRunTime},");
            sb.Append($"{config.StopIntervalTime},");
            sb.Append($"{loadMotorId},");
            sb.Append($"{config.ForwardLoadPWM},");
            sb.Append($"{config.ReverseLoadPWM},");
            sb.Append($"{config.LoadDelayTime}");

            return sb.ToString();
        }

        public List<ClientInfo> GetConnectedClients()
        {
            return _clients.Values.Select(c => new ClientInfo
            {
                ClientId = c.ClientId,
                DeviceId = c.DeviceId,
                IpAddress = ((IPEndPoint)c.TcpClient.Client.RemoteEndPoint!).Address.ToString(),
                Port = ((IPEndPoint)c.TcpClient.Client.RemoteEndPoint!).Port,
                ConnectedTime = c.ConnectedTime
            }).ToList();
        }
    }

    public class ClientConnection : IDisposable
    {
        public string ClientId { get; }
        public TcpClient TcpClient { get; }
        public string? DeviceId { get; set; }
        public DateTime ConnectedTime { get; }

        public ClientConnection(string clientId, TcpClient tcpClient)
        {
            ClientId = clientId;
            TcpClient = tcpClient;
            ConnectedTime = DateTime.Now;
        }

        public void Dispose()
        {
            TcpClient?.Close();
        }
    }

    public class ClientInfo : ObservableObject
    {
        private string _clientId = string.Empty;
        private string? _deviceId;
        private string _ipAddress = string.Empty;
        private int _port;
        private DateTime _connectedTime;
        private string _newDeviceId = string.Empty;

        public string ClientId 
        { 
            get => _clientId; 
            set => SetProperty(ref _clientId, value); 
        }

        public string? DeviceId 
        { 
            get => _deviceId; 
            set => SetProperty(ref _deviceId, value); 
        }

        public string IpAddress 
        { 
            get => _ipAddress; 
            set => SetProperty(ref _ipAddress, value); 
        }

        public int Port 
        { 
            get => _port; 
            set => SetProperty(ref _port, value); 
        }

        public DateTime ConnectedTime 
        { 
            get => _connectedTime; 
            set => SetProperty(ref _connectedTime, value); 
        }

        public string NewDeviceId
        {
            get => _newDeviceId;
            set => SetProperty(ref _newDeviceId, value);
        }
    }
}
