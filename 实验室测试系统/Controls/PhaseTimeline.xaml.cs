using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace LabTestSystem.Controls
{
    public partial class PhaseTimeline : UserControl
    {
        public PhaseTimeline()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty TotalTimeProperty =
            DependencyProperty.Register("TotalTime", typeof(int), typeof(PhaseTimeline), new PropertyMetadata(0, OnTotalTimeChanged));

        public int TotalTime
        {
            get { return (int)GetValue(TotalTimeProperty); }
            set { SetValue(TotalTimeProperty, value); }
        }

        public static readonly DependencyProperty PhasesProperty =
            DependencyProperty.Register("Phases", typeof(IEnumerable), typeof(PhaseTimeline), new PropertyMetadata(null));

        public IEnumerable Phases
        {
            get { return (IEnumerable)GetValue(PhasesProperty); }
            set { SetValue(PhasesProperty, value); }
        }

        public static readonly DependencyProperty AddPhaseCommandProperty =
            DependencyProperty.Register("AddPhaseCommand", typeof(ICommand), typeof(PhaseTimeline), new PropertyMetadata(null));

        public ICommand AddPhaseCommand
        {
            get { return (ICommand)GetValue(AddPhaseCommandProperty); }
            set { SetValue(AddPhaseCommandProperty, value); }
        }

        public static readonly DependencyProperty AccentColorProperty =
            DependencyProperty.Register("AccentColor", typeof(Brush), typeof(PhaseTimeline), new PropertyMetadata(Brushes.Blue));

        public Brush AccentColor
        {
            get { return (Brush)GetValue(AccentColorProperty); }
            set { SetValue(AccentColorProperty, value); }
        }

        private static void OnTotalTimeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is PhaseTimeline timeline)
            {
                timeline.DrawRuler();
            }
        }

        private void RulerCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            DrawRuler();
        }

        private void DrawRuler()
        {
            RulerCanvas.Children.Clear();
            if (TotalTime <= 0 || RulerCanvas.ActualWidth <= 0) return;

            double width = RulerCanvas.ActualWidth;
            double height = RulerCanvas.ActualHeight;

            // Draw 10 segments
            for (int i = 1; i < 10; i++)
            {
                double x = (width / 10.0) * i;
                var line = new Line
                {
                    X1 = x,
                    Y1 = height - 5,
                    X2 = x,
                    Y2 = height,
                    Stroke = Brushes.Gray,
                    StrokeThickness = 1,
                    Opacity = 0.5
                };
                RulerCanvas.Children.Add(line);
            }
        }

        private void Timeline_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (TotalTime <= 0) return;

            var position = e.GetPosition(TimelineContainer);
            double ratio = position.X / TimelineContainer.ActualWidth;
            int time = (int)(ratio * TotalTime);

            // Snap to nearest 100ms for cleaner values
            time = (int)Math.Round(time / 100.0) * 100;
            if (time < 0) time = 0;
            if (time > TotalTime) time = TotalTime;

            if (AddPhaseCommand != null && AddPhaseCommand.CanExecute(time))
            {
                AddPhaseCommand.Execute(time);
            }
        }
    }
}
