using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Text.Json;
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

        private void Load()
        {
            
            if (File.Exists("trainingList.json"))
            {
                try
                {
                    var items = JsonSerializer.Deserialize<ObservableCollection<TrainingSession>>(File.ReadAllText("trainingList.json"));
                    if (items != null)
                    {
                        TrainingList = items;
                        return;
                    }
                }
                catch
                {
                    MessageBox.Show("Не удалось загрузить из файла", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        public void Save()
        {
            File.WriteAllText("trainingList.json", JsonSerializer.Serialize(TrainingList));
        }

        public ObservableCollection<TrainingSession> TrainingList { get; set; } = new();

        public TrainingSession? SelectedSession { get; set; }
        public MainWindow()
        {
            InitializeComponent();

            Load();
           
                

            DataContext = this;
        }

        private void Create_Click(object sender, RoutedEventArgs e)
        {
            var window = new TrainingSessionWindow(TrainingList);
            window.Owner = this;
            window.ShowDialog();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedSession == null)
            {
                MessageBox.Show("Выберите тренировку для редактирования", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var window = new TrainingSessionWindow(TrainingList, SelectedSession);
            window.Owner = this;
            window.ShowDialog();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedSession != null)
            {
                TrainingList.Remove(SelectedSession);
                Save();
            }


        }
    }
}