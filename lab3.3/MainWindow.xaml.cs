using System.Windows;
using System.Windows.Media.Animation;

namespace PulsarDemo
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            
            var offsetAnimation = new DoubleAnimation
            {
                From = 0.0,
                To = 0.75,
                Duration = new Duration(System.TimeSpan.FromSeconds(2.5)),
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever
            };

            innerColor.BeginAnimation(System.Windows.Media.GradientStop.OffsetProperty, offsetAnimation);
        }
    }
}