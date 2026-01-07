namespace LabTestSystem.Models
{
    public class TestRecord
    {
        public int Id { get; set; }
        public string? DeviceId { get; set; }
        public int MotorId { get; set; }
        public DateTime TestTime { get; set; }
        public bool IsQualified { get; set; }
        public double AverageSpeed { get; set; }
        public double AverageCurrent { get; set; }
        public double AverageTemperature { get; set; }
        public int TestDuration { get; set; }
        public string? Remarks { get; set; }
    }

    public class CurrentData
    {
        public int Id { get; set; }
        public string? DeviceId { get; set; }
        public int MotorId { get; set; }
        public DateTime RecordTime { get; set; }
        public double Current { get; set; }
    }

    public class PositionData
    {
        public int Id { get; set; }
        public string? DeviceId { get; set; }
        public int MotorId { get; set; }
        public DateTime RecordTime { get; set; }
        public double Position { get; set; }
        public double Speed { get; set; }
    }

    public class MotorRealtimeLog
    {
        public int Id { get; set; }
        public string? DeviceId { get; set; }
        public int MotorId { get; set; }
        public DateTime LogTime { get; set; }
        public double Voltage { get; set; }
        public double Current { get; set; }
        public double Speed { get; set; }
        public double Temperature { get; set; }
        public int Direction { get; set; }
        public int ErrorCode { get; set; }
        public bool IsEnabled { get; set; }
    }
}
