using System.Data;
using System.Data.SqlClient;
using LabTestSystem.Models;

namespace LabTestSystem.Services
{
    public class DatabaseService
    {
        private string? _connectionString;

        public bool IsConnected { get; private set; }

        public async Task<bool> TestConnectionAsync(string serverIp, string databaseName, string username, string password)
        {
            try
            {
                var connString = BuildConnectionString(serverIp, databaseName, username, password);
                using var connection = new SqlConnection(connString);
                await connection.OpenAsync();
                _connectionString = connString;
                IsConnected = true;
                return true;
            }
            catch (Exception)
            {
                IsConnected = false;
                return false;
            }
        }

        public void SetConnectionString(string connectionString)
        {
            _connectionString = connectionString;
            IsConnected = !string.IsNullOrEmpty(connectionString);
        }

        public string? GetConnectionString() => _connectionString;

        private string BuildConnectionString(string serverIp, string databaseName, string username, string password)
        {
            return $"Server={serverIp};Database={databaseName};User Id={username};Password={password};TrustServerCertificate=True;";
        }

        public async Task SaveTestRecordAsync(TestRecord record)
        {
            if (string.IsNullOrEmpty(_connectionString))
                throw new InvalidOperationException("Database not connected");

            const string sql = @"
                INSERT INTO TestRecords 
                (DeviceId, MotorId, TestTime, IsQualified, AverageSpeed, AverageCurrent, AverageTemperature, TestDuration, Remarks)
                VALUES 
                (@DeviceId, @MotorId, @TestTime, @IsQualified, @AverageSpeed, @AverageCurrent, @AverageTemperature, @TestDuration, @Remarks)";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            
            command.Parameters.AddWithValue("@DeviceId", record.DeviceId ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@MotorId", record.MotorId);
            command.Parameters.AddWithValue("@TestTime", record.TestTime);
            command.Parameters.AddWithValue("@IsQualified", record.IsQualified);
            command.Parameters.AddWithValue("@AverageSpeed", record.AverageSpeed);
            command.Parameters.AddWithValue("@AverageCurrent", record.AverageCurrent);
            command.Parameters.AddWithValue("@AverageTemperature", record.AverageTemperature);
            command.Parameters.AddWithValue("@TestDuration", record.TestDuration);
            command.Parameters.AddWithValue("@Remarks", record.Remarks ?? (object)DBNull.Value);

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
        }

        public async Task SaveCurrentDataAsync(CurrentData data)
        {
            if (string.IsNullOrEmpty(_connectionString))
                throw new InvalidOperationException("Database not connected");

            const string sql = @"
                INSERT INTO CurrentData 
                (DeviceId, MotorId, RecordTime, [Current])
                VALUES 
                (@DeviceId, @MotorId, @RecordTime, @Current)";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            
            command.Parameters.AddWithValue("@DeviceId", data.DeviceId ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@MotorId", data.MotorId);
            command.Parameters.AddWithValue("@RecordTime", data.RecordTime);
            command.Parameters.AddWithValue("@Current", data.Current);

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
        }

        public async Task SavePositionDataAsync(PositionData data)
        {
            if (string.IsNullOrEmpty(_connectionString))
                throw new InvalidOperationException("Database not connected");

            const string sql = @"
                INSERT INTO PositionData 
                (DeviceId, MotorId, RecordTime, Position, Speed)
                VALUES 
                (@DeviceId, @MotorId, @RecordTime, @Position, @Speed)";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            
            command.Parameters.AddWithValue("@DeviceId", data.DeviceId ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@MotorId", data.MotorId);
            command.Parameters.AddWithValue("@RecordTime", data.RecordTime);
            command.Parameters.AddWithValue("@Position", data.Position);
            command.Parameters.AddWithValue("@Speed", data.Speed);

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
        }

        public async Task SaveRealtimeLogAsync(MotorRealtimeLog log)
        {
            if (string.IsNullOrEmpty(_connectionString))
                throw new InvalidOperationException("Database not connected");

            const string sql = @"
                INSERT INTO MotorRealtimeLogs 
                (DeviceId, MotorId, LogTime, Voltage, [Current], Speed, Temperature, Direction, ErrorCode, IsEnabled)
                VALUES 
                (@DeviceId, @MotorId, @LogTime, @Voltage, @Current, @Speed, @Temperature, @Direction, @ErrorCode, @IsEnabled)";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            
            command.Parameters.AddWithValue("@DeviceId", log.DeviceId ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@MotorId", log.MotorId);
            command.Parameters.AddWithValue("@LogTime", log.LogTime);
            command.Parameters.AddWithValue("@Voltage", log.Voltage);
            command.Parameters.AddWithValue("@Current", log.Current);
            command.Parameters.AddWithValue("@Speed", log.Speed);
            command.Parameters.AddWithValue("@Temperature", log.Temperature);
            command.Parameters.AddWithValue("@Direction", log.Direction);
            command.Parameters.AddWithValue("@ErrorCode", log.ErrorCode);
            command.Parameters.AddWithValue("@IsEnabled", log.IsEnabled);

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
        }

        public async Task<List<TestRecord>> GetTestRecordsAsync(DateTime? startDate = null, DateTime? endDate = null, string? deviceId = null)
        {
            if (string.IsNullOrEmpty(_connectionString))
                throw new InvalidOperationException("Database not connected");

            var sql = "SELECT * FROM TestRecords WHERE 1=1";
            var parameters = new List<SqlParameter>();

            if (startDate.HasValue)
            {
                sql += " AND TestTime >= @StartDate";
                parameters.Add(new SqlParameter("@StartDate", startDate.Value));
            }

            if (endDate.HasValue)
            {
                sql += " AND TestTime <= @EndDate";
                parameters.Add(new SqlParameter("@EndDate", endDate.Value));
            }

            if (!string.IsNullOrEmpty(deviceId))
            {
                sql += " AND DeviceId = @DeviceId";
                parameters.Add(new SqlParameter("@DeviceId", deviceId));
            }

            sql += " ORDER BY TestTime DESC";

            var records = new List<TestRecord>();

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddRange(parameters.ToArray());

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                records.Add(new TestRecord
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    DeviceId = reader.IsDBNull(reader.GetOrdinal("DeviceId")) ? null : reader.GetString(reader.GetOrdinal("DeviceId")),
                    MotorId = reader.GetInt32(reader.GetOrdinal("MotorId")),
                    TestTime = reader.GetDateTime(reader.GetOrdinal("TestTime")),
                    IsQualified = reader.GetBoolean(reader.GetOrdinal("IsQualified")),
                    AverageSpeed = reader.GetDouble(reader.GetOrdinal("AverageSpeed")),
                    AverageCurrent = reader.GetDouble(reader.GetOrdinal("AverageCurrent")),
                    AverageTemperature = reader.GetDouble(reader.GetOrdinal("AverageTemperature")),
                    TestDuration = reader.GetInt32(reader.GetOrdinal("TestDuration")),
                    Remarks = reader.IsDBNull(reader.GetOrdinal("Remarks")) ? null : reader.GetString(reader.GetOrdinal("Remarks"))
                });
            }

            return records;
        }

        public async Task<List<MotorRealtimeLog>> GetRealtimeLogsAsync(string? deviceId, DateTime? startTime, DateTime? endTime)
        {
            if (string.IsNullOrEmpty(_connectionString))
                throw new InvalidOperationException("Database not connected");

            var sql = "SELECT * FROM MotorRealtimeLogs WHERE 1=1";
            var parameters = new List<SqlParameter>();

            if (!string.IsNullOrEmpty(deviceId))
            {
                sql += " AND DeviceId = @DeviceId";
                parameters.Add(new SqlParameter("@DeviceId", deviceId));
            }

            if (startTime.HasValue)
            {
                sql += " AND LogTime >= @StartTime";
                parameters.Add(new SqlParameter("@StartTime", startTime.Value));
            }

            if (endTime.HasValue)
            {
                sql += " AND LogTime <= @EndTime";
                parameters.Add(new SqlParameter("@EndTime", endTime.Value));
            }

            sql += " ORDER BY LogTime DESC";

            // Limit results to avoid memory issues with large datasets
            sql = sql.Replace("SELECT *", "SELECT TOP 5000 *");

            var logs = new List<MotorRealtimeLog>();

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddRange(parameters.ToArray());

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                logs.Add(new MotorRealtimeLog
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    DeviceId = reader.IsDBNull(reader.GetOrdinal("DeviceId")) ? null : reader.GetString(reader.GetOrdinal("DeviceId")),
                    MotorId = reader.GetInt32(reader.GetOrdinal("MotorId")),
                    LogTime = reader.GetDateTime(reader.GetOrdinal("LogTime")),
                    Voltage = reader.GetDouble(reader.GetOrdinal("Voltage")),
                    Current = reader.GetDouble(reader.GetOrdinal("Current")),
                    Speed = reader.GetDouble(reader.GetOrdinal("Speed")),
                    Temperature = reader.GetDouble(reader.GetOrdinal("Temperature")),
                    Direction = reader.GetInt32(reader.GetOrdinal("Direction")),
                    ErrorCode = reader.GetInt32(reader.GetOrdinal("ErrorCode")),
                    IsEnabled = reader.GetBoolean(reader.GetOrdinal("IsEnabled"))
                });
            }

            return logs;
        }

        public async Task InitializeDatabaseAsync()
        {
            if (string.IsNullOrEmpty(_connectionString))
                throw new InvalidOperationException("Database not connected");

            var createTablesSql = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='TestRecords' AND xtype='U')
                CREATE TABLE TestRecords (
                    Id INT PRIMARY KEY IDENTITY(1,1),
                    DeviceId NVARCHAR(50),
                    MotorId INT NOT NULL,
                    TestTime DATETIME NOT NULL,
                    IsQualified BIT NOT NULL,
                    AverageSpeed FLOAT,
                    AverageCurrent FLOAT,
                    AverageTemperature FLOAT,
                    TestDuration INT,
                    Remarks NVARCHAR(500)
                );

                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='CurrentData' AND xtype='U')
                CREATE TABLE CurrentData (
                    Id INT PRIMARY KEY IDENTITY(1,1),
                    DeviceId NVARCHAR(50),
                    MotorId INT NOT NULL,
                    RecordTime DATETIME NOT NULL,
                    [Current] FLOAT NOT NULL
                );

                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='PositionData' AND xtype='U')
                CREATE TABLE PositionData (
                    Id INT PRIMARY KEY IDENTITY(1,1),
                    DeviceId NVARCHAR(50),
                    MotorId INT NOT NULL,
                    RecordTime DATETIME NOT NULL,
                    Position FLOAT NOT NULL,
                    Speed FLOAT NOT NULL
                );

                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='MotorRealtimeLogs' AND xtype='U')
                CREATE TABLE MotorRealtimeLogs (
                    Id INT PRIMARY KEY IDENTITY(1,1),
                    DeviceId NVARCHAR(50),
                    MotorId INT NOT NULL,
                    LogTime DATETIME NOT NULL,
                    Voltage FLOAT NOT NULL,
                    [Current] FLOAT NOT NULL,
                    Speed FLOAT NOT NULL,
                    Temperature FLOAT NOT NULL,
                    Direction INT NOT NULL,
                    ErrorCode INT NOT NULL,
                    IsEnabled BIT NOT NULL
                );

                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='DeviceLogs' AND xtype='U')
                CREATE TABLE DeviceLogs (
                    Id INT PRIMARY KEY IDENTITY(1,1),
                    DeviceId NVARCHAR(50),
                    LogTime DATETIME NOT NULL,
                    LogLevel NVARCHAR(20),
                    Message NVARCHAR(MAX)
                );";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(createTablesSql, connection);

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
        }
    }
}
