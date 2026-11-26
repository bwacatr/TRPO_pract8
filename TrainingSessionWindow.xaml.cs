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
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace TRPO_pract8
{
    /// <summary>
    /// Логика взаимодействия для TrainingSessionWindow.xaml
    /// </summary>
    public partial class TrainingSessionWindow : Window
    {
        bool _isEditing = false;
        public TrainingSessionWindow(bool isEditing)
        {
            InitializeComponent();

            if (isEditing)
            {
                _isEditing = true;
                titleBlock.Text = "Редактирование тренировки";
            }
            else
            {
                titleBlock.Text = "Создание тренировки";
            }
        }

        private void Save(object sender, RoutedEventArgs e)
        {

        }
    }
}
