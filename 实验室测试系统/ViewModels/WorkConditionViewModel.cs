using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using LabTestSystem.Core;
using LabTestSystem.Models;
using LabTestSystem.Services;

namespace LabTestSystem.ViewModels
{
    public class WorkConditionViewModel : ObservableObject
    {
        private readonly TcpServerService _tcpService;
        private WorkConditionPreset? _selectedPreset;
        private const string ConfigFileName = "work_conditions.json";

        public WorkConditionViewModel(TcpServerService tcpService)
        {
            _tcpService = tcpService;
            Presets = new ObservableCollection<WorkConditionPreset>();

            NewPresetCommand = new RelayCommand(OnNewPreset);
            DeletePresetCommand = new RelayCommand(OnDeletePreset, o => SelectedPreset != null);
            SaveCommand = new RelayCommand(OnSave);
            AddPhaseAtTimeCommand = new RelayCommand(OnAddPhaseAtTime);
            
            LoadPresets();
        }

        public ObservableCollection<WorkConditionPreset> Presets { get; }

        public WorkConditionPreset? SelectedPreset
        {
            get => _selectedPreset;
            set => SetProperty(ref _selectedPreset, value);
        }

        public RelayCommand NewPresetCommand { get; }
        public RelayCommand DeletePresetCommand { get; }
        public RelayCommand SaveCommand { get; }
        public RelayCommand AddPhaseAtTimeCommand { get; }

        private void LoadPresets()
        {
            if (File.Exists(ConfigFileName))
            {
                try
                {
                    var json = File.ReadAllText(ConfigFileName);
                    var presets = JsonSerializer.Deserialize<ObservableCollection<WorkConditionPreset>>(json);
                    if (presets != null)
                    {
                        Presets.Clear();
                        foreach (var p in presets) Presets.Add(p);
                    }
                }
                catch
                {
                    // Ignore errors, load defaults
                }
            }

            if (Presets.Count == 0)
            {
                LoadDefaultPresets();
            }
            
            SelectedPreset = Presets.FirstOrDefault();
        }

        private void LoadDefaultPresets()
        {
            var customPreset = new WorkConditionPreset
            {
                Name = "Default Motor Custom",
                Type = WorkConditionType.MotorCustom
            };
            customPreset.MotorCustomConfig.Phases.Add(new CustomPhase { StartTime = 0, State = 1, PWM = 5000 });
            customPreset.MotorCustomConfig.Phases.Add(new CustomPhase { StartTime = 10000, State = 0, PWM = 0 });
            Presets.Add(customPreset);

            var pairPreset = new WorkConditionPreset
            {
                Name = "Default Pair Custom",
                Type = WorkConditionType.MotorPairCustom
            };
            pairPreset.MotorPairCustomConfig.Phases.Add(new MotorPairPhase 
            { 
                StartTime = 0, 
                MainMotorDirection = 1, 
                MainMotorPWM = 5000, 
                LoadMotorPWM = 2000, 
                LoadDelay = 1000 
            });
            Presets.Add(pairPreset);
        }

        private void OnNewPreset(object? obj)
        {
            var newPreset = new WorkConditionPreset
            {
                Name = $"New Preset {Presets.Count + 1}",
                Type = WorkConditionType.MotorCustom
            };
            Presets.Add(newPreset);
            SelectedPreset = newPreset;
        }

        private void OnDeletePreset(object? obj)
        {
            if (SelectedPreset != null)
            {
                var index = Presets.IndexOf(SelectedPreset);
                Presets.Remove(SelectedPreset);
                SelectedPreset = Presets.Count > 0 ? Presets[Math.Max(0, index - 1)] : null;
            }
        }

        private void OnSave(object? obj)
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                var json = JsonSerializer.Serialize(Presets, options);
                File.WriteAllText(ConfigFileName, json);
                System.Windows.MessageBox.Show("Configuration saved successfully!", "Success", 
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Failed to save: {ex.Message}", "Error", 
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        private void OnAddPhaseAtTime(object? obj)
        {
            if (SelectedPreset == null || obj is not int time) return;

            if (SelectedPreset.Type == WorkConditionType.MotorCustom)
            {
                var config = SelectedPreset.MotorCustomConfig;
                if (time > config.TotalCycleTime) return;

                var newPhase = new CustomPhase { StartTime = time, State = 0, PWM = 0 };
                InsertPhaseSorted(config.Phases, newPhase);
            }
            else if (SelectedPreset.Type == WorkConditionType.MotorPairCustom)
            {
                var config = SelectedPreset.MotorPairCustomConfig;
                if (time > config.TotalCycleTime) return;

                var newPhase = new MotorPairPhase 
                { 
                    StartTime = time, 
                    MainMotorDirection = 0, 
                    MainMotorPWM = 0, 
                    LoadMotorPWM = 0, 
                    LoadDelay = 0 
                };
                InsertPhaseSorted(config.Phases, newPhase);
            }
        }

        private void InsertPhaseSorted<T>(ObservableCollection<T> collection, T newItem) where T : IPhase
        {
            // Find insertion index
            int index = 0;
            while (index < collection.Count && collection[index].StartTime < newItem.StartTime)
            {
                index++;
            }
            collection.Insert(index, newItem);
        }
    }
}
