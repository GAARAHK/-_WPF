using LabTestSystem.Models;

namespace LabTestSystem.Services
{
    public class CommandParserService
    {
        public DeviceMotorStatus? ParseStatus(string data)
        {
            if (string.IsNullOrWhiteSpace(data)) return null;

            // Check for the prefix
            // The user specified response format: AT+MotorStatusQuery=...
            // It might also be just the values if it's an upload, but let's stick to the spec.
            // We should be flexible.
            
            string content = data;
            if (data.StartsWith("AT+MotorStatusQuery="))
            {
                content = data.Substring("AT+MotorStatusQuery=".Length);
            }
            else if (data.StartsWith("AT+MotorStatusUpLoad="))
            {
                content = data.Substring("AT+MotorStatusUpLoad=".Length);
            }
            else if (data.StartsWith("STATUS:")) // Legacy support if needed
            {
                // Handle legacy format if necessary, or ignore
                return null; 
            }
            else
            {
                // If it doesn't match known prefixes, maybe check if it matches the pattern directly?
                // For now, strict parsing based on user requirement.
                return null;
            }

            try
            {
                var parts = content.Split(',');
                if (parts.Length < 10) return null;

                return new DeviceMotorStatus
                {
                    DeviceId = parts[0].Trim(),
                    MotorId = int.Parse(parts[1]),
                    IsEnabled = parts[2].Trim() == "1" || parts[2].Trim().ToLower() == "true",
                    Voltage = double.Parse(parts[3]),
                    Current = double.Parse(parts[4]),
                    Direction = int.Parse(parts[5]),
                    Temperature = double.Parse(parts[6]),
                    Speed = double.Parse(parts[7]),
                    ErrorCode = int.Parse(parts[8]),
                    HardwareVersion = parts[9].Trim()
                };
            }
            catch
            {
                return null;
            }
        }
    }
}
