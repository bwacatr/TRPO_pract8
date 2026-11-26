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

namespace TRPO_pract8
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        public TrainingList trainingList { get; set; } = new();

        public TrainingSession? SelectedSession { get; set; }
        public MainWindow()
        {
            InitializeComponent();

           
                

            DataContext = this;
        }

        private void Create_Click(object sender, RoutedEventArgs e)
        {
            var window = new TrainingSessionWindow(false);
            window.Owner = this;
            window.ShowDialog();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            var window = new TrainingSessionWindow(true);
            window.Owner = this;
            window.ShowDialog();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedSession != null)
            {
                trainingList.RemoveSession(SelectedSession);
            }
        }
    }
}