using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace pract1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            AnimateBackground();
        }

        private void AnimateBackground()
        {
            var colorAnimation1 = new ColorAnimation(Colors.Red, Colors.Green, TimeSpan.FromSeconds(3))
            {
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever
            };
            var colorAnimation2 = new ColorAnimation(Colors.Blue, Colors.Yellow, TimeSpan.FromSeconds(3))
            {
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever
            };
            GradientBackground.GradientStops[0].BeginAnimation(GradientStop.ColorProperty, colorAnimation1);
            GradientBackground.GradientStops[1].BeginAnimation(GradientStop.ColorProperty, colorAnimation2);
        }
    }
}