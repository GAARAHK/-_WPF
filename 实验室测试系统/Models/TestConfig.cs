namespace LabTestSystem.Models
{
    public class TestConfig
    {
        // Time in milliseconds
        public int LoadDelayTime { get; set; } = 1000; // 延时时间
        public int ForwardRunTime { get; set; } = 5000; // 正转时间 (Example default)
        public int StopIntervalTime { get; set; } = 2000; // 正转停止时间 (Example default)
        
        // Main Motor Settings
        public int TargetSpeed { get; set; } = 1000; // RPM
        public bool IsSpeedControlMode { get; set; } = true; // True=Speed, False=OpenLoop/Torque

        // PID Parameters (for Speed Control)
        public double P { get; set; } = 1.0;
        public double I { get; set; } = 0.1;
        public double D { get; set; } = 0.0;

        // PWM 0-10000
        public int ForwardLoadPWM { get; set; } = 1000;
        public int ReverseLoadPWM { get; set; } = 1000;

        // Limits
        public const int MaxPWM = 10000;
        public const int MinPWM = 0;
    }

    public class MotorStatus
    {
        public int MotorId { get; set; }
        public double CurrentSpeed { get; set; }
        public double CurrentCurrent { get; set; } // Amps
        public double Temperature { get; set; }
        public string State { get; set; } = "Stopped"; // Stopped, Forward, Reverse
    }
}
