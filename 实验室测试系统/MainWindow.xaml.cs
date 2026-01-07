using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using LabTestSystem.ViewModels;
using Wpf.Ui.Controls;
using Wpf.Ui.Appearance;

namespace 实验室测试系统
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : FluentWindow
    {
        private bool _isDarkTheme = true;

        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
            
            // 初始化深色主题
            ApplicationThemeManager.Apply(
                ApplicationTheme.Dark,
                WindowBackdropType.Mica,
                true
            );
        }

        private void ThemeToggleButton_Click(object sender, RoutedEventArgs e)
        {
            _isDarkTheme = !_isDarkTheme;
            
            // 切换主题
            var theme = _isDarkTheme ? ApplicationTheme.Dark : ApplicationTheme.Light;
            
            ApplicationThemeManager.Apply(
                theme,
                WindowBackdropType.Mica,
                true
            );
            
            // 输出日志用于调试
            System.Diagnostics.Debug.WriteLine($"主题已切换到: {(_isDarkTheme ? "深色" : "浅色")}");
        }

        private void AccentColorComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ComboBox comboBox && comboBox.SelectedItem is ComboBoxItem item && item.Tag is string colorCode)
            {
                try
                {
                    var color = (Color)ColorConverter.ConvertFromString(colorCode);
                    var brush = new SolidColorBrush(color);
                    
                    // Update resources globally
                    Application.Current.Resources["SystemAccentColorLight1Brush"] = brush;
                    Application.Current.Resources["SystemFillColorSuccessBrush"] = brush; // For simplicity, link success to accent or keep separate? 
                    // Let's only update the "Accent" one primarily.
                    // Actually, "SystemAccentColorLight1Brush" is what I used in many places.
                    // But I also used "SystemFillColorSuccessBrush" etc. for specific states.
                    // To make the "Theme" feel real, I should update the "Primary" or "Accent" brush.
                    
                    // Note: Wpf.Ui might have its own way, but overriding the resource key works for DynamicResource.
                }
                catch { }
            }
        }
    }
}