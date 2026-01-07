namespace LabTestSystem.Models
{
    public class DeviceMotorStatus
    {
        public string DeviceId { get; set; } = string.Empty;
        public int MotorId { get; set; }
        public bool IsEnabled { get; set; }
        public double Voltage { get; set; } // mV
        public double Current { get; set; } // mA
        public int Direction { get; set; } // 1: CW, 2: CCW
        public double Temperature { get; set; }
        public double Speed { get; set; }
        public int ErrorCode { get; set; }
        public string HardwareVersion { get; set; } = string.Empty;
    }
}
