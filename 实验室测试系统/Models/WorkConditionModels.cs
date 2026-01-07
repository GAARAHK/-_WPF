using System.Collections.ObjectModel;
using LabTestSystem.Core;

namespace LabTestSystem.Models
{
    public enum WorkConditionType
    {
        MotorCustom, // AT+MotorRunCustom
        MotorPairCustom // AT+MotorPairRunCustom
    }

    public interface IPhase
    {
        int StartTime { get; set; }
    }

    public class CustomPhase : ObservableObject, IPhase
    {
        private int _startTime;
        private int _state; // 0=Stop, 1=CW, 2=CCW
        private int _pwm;

        public int StartTime { get => _startTime; set => SetProperty(ref _startTime, value); }
        public int State { get => _state; set => SetProperty(ref _state, value); }
        public int PWM { get => _pwm; set => SetProperty(ref _pwm, value); }
    }

    public class MotorCustomConfig : ObservableObject
    {
        private int _totalCycleTime = 50000;
        private int _repeatCount = 1;
        private ObservableCollection<CustomPhase> _phases = new();

        public int TotalCycleTime { get => _totalCycleTime; set => SetProperty(ref _totalCycleTime, value); }
        public int RepeatCount { get => _repeatCount; set => SetProperty(ref _repeatCount, value); }
        public ObservableCollection<CustomPhase> Phases { get => _phases; set => SetProperty(ref _phases, value); }
    }

    public class MotorPairPhase : ObservableObject, IPhase
    {
        private int _startTime;
        private int _mainMotorDirection; // 0=Stop, 1=CW, 2=CCW
        private int _mainMotorPWM;
        private int _loadMotorPWM;
        private int _loadDelay;

        public int StartTime { get => _startTime; set => SetProperty(ref _startTime, value); }
        public int MainMotorDirection { get => _mainMotorDirection; set => SetProperty(ref _mainMotorDirection, value); }
        public int MainMotorPWM { get => _mainMotorPWM; set => SetProperty(ref _mainMotorPWM, value); }
        public int LoadMotorPWM { get => _loadMotorPWM; set => SetProperty(ref _loadMotorPWM, value); }
        public int LoadDelay { get => _loadDelay; set => SetProperty(ref _loadDelay, value); }
    }

    public class MotorPairCustomConfig : ObservableObject
    {
        private int _totalCycleTime = 5000;
        private int _repeatCount = 5;
        private ObservableCollection<MotorPairPhase> _phases = new();

        public int TotalCycleTime { get => _totalCycleTime; set => SetProperty(ref _totalCycleTime, value); }
        public int RepeatCount { get => _repeatCount; set => SetProperty(ref _repeatCount, value); }
        public ObservableCollection<MotorPairPhase> Phases { get => _phases; set => SetProperty(ref _phases, value); }
    }

    public class WorkConditionPreset : ObservableObject
    {
        private string _name = "New Preset";
        private WorkConditionType _type;
        private MotorCustomConfig _motorCustomConfig = new();
        private MotorPairCustomConfig _motorPairCustomConfig = new();

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public WorkConditionType Type
        {
            get => _type;
            set => SetProperty(ref _type, value);
        }

        public MotorCustomConfig MotorCustomConfig
        {
            get => _motorCustomConfig;
            set => SetProperty(ref _motorCustomConfig, value);
        }

        public MotorPairCustomConfig MotorPairCustomConfig
        {
            get => _motorPairCustomConfig;
            set => SetProperty(ref _motorPairCustomConfig, value);
        }
    }
}
