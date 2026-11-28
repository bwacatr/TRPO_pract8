using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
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
    /// Логика взаимодействия для TrainingSessionWindow.xaml
    /// </summary>
    public partial class TrainingSessionWindow : Window
    {

        ObservableCollection<TrainingSession> trainingList;
        TrainingSession? originalTraining;
        TrainingSession currentTraining;
        bool isEditing = false;

        public TrainingSessionWindow(ObservableCollection<TrainingSession> trainingList, TrainingSession? training = null)
        {
            

            InitializeComponent();

            this.trainingList = trainingList;
            originalTraining = training;

            if (originalTraining != null)
            {
                titleBlock.Text = "Редактирование тренировки";

                currentTraining = new TrainingSession
                {
                    Type = originalTraining.Type,
                    Date = originalTraining.Date,
                    Load = originalTraining.Load,
                    Duration = originalTraining.Duration,
                    Description = originalTraining.Description
                };
            }
            else
            {
                titleBlock.Text = "Создание тренировки";
                currentTraining = new TrainingSession
                {
                    Date = DateTime.Today
                };

                
            }

            DataContext = currentTraining;
        }

        private void Save(object sender, RoutedEventArgs e)
        {


            if (Validation.GetHasError(datePicker) ||
         Validation.GetHasError(comboBoxType) ||
         Validation.GetHasError(durationBox) ||
         Validation.GetHasError(loadBox))
            {
                MessageBox.Show("Исправьте ошибки перед сохранением.");
                return;
            }

            if (originalTraining == null)
            {
                trainingList.Add(currentTraining);
            }
            else
            {
                originalTraining.Type = currentTraining.Type;
                originalTraining.Date = currentTraining.Date;
                originalTraining.Load = currentTraining.Load;
                originalTraining.Duration = currentTraining.Duration;
                originalTraining.Description = currentTraining.Description;
            }
            
            File.WriteAllText("trainingList.json", JsonSerializer.Serialize(trainingList));

            this.Close();
        }
    }
}
