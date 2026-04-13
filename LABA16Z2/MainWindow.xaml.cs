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

namespace LABA16Z2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void RunButton_MouseEnter(object sender, MouseEventArgs e)
        {
            Random rnd = new Random();
            double maxLeft = MainCanvas.ActualWidth - RunButton.ActualWidth;
            double maxTop = MainCanvas.ActualHeight - RunButton.ActualHeight;

            double newLeft = rnd.NextDouble() * maxLeft;
            double newTop = rnd.NextDouble() * maxTop;

            Canvas.SetLeft(RunButton, newLeft);
            Canvas.SetTop(RunButton, newTop);
        }
    }
}

   