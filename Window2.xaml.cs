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
using System.IO;

namespace sss
{
    public partial class Window2 : Window
    {
        private const string VisualImagePath = "visual.jpg";

        public bool MainFormClosing { get; set; } = false; // true, если главное окно закрывается пункт 4.2

        public Window2(MainWindow mainWindow) // принимает ссылку на главное окно
        {
            InitializeComponent();

            this.Closed += Window2_Closed; // подписка на событие закрытия окна

            DisplayVisualContent(VisualImagePath); // первая загрузка визуала пункт 2
        }

        // отображение визуала
        public void DisplayVisualContent(string imagePath) // метод для показа изображения
        {
            try // блок для обработки ошибок загрузки 
            {
                WarningText.Visibility = Visibility.Collapsed; // скрываем плашку (предупреждение)
                VisualGrid.Background = Brushes.White;

                // ОТКАЗ-002: искусственное изменение пути для имитации сбоя
                string problematicPath = "visual\\картинка.jpg";

                if (System.IO.File.Exists(imagePath)) // существует ли файл
                {
                    VisualImage.Visibility = Visibility.Visible; // показ фотки

                    // Используем некорректный путь для вызова критического исключения
                    string fullPath = System.IO.Path.GetFullPath(problematicPath); // получение полного пути

                    BitmapImage bitmap = new BitmapImage(); // создание объекта для загрузки
                    bitmap.BeginInit(); // начало
                    // ОТКАЗ-002: вызов исключения при создании из некорректного пути
                    bitmap.UriSource = new Uri(fullPath, UriKind.Absolute); // установка источника
                    bitmap.CacheOption = BitmapCacheOption.OnLoad; // загрузка сразу
                    bitmap.EndInit(); // завершение

                    VisualImage.Source = bitmap; // отображение
                }
                else
                {
                    // если фотка не найдена в проекте
                    VisualImage.Source = null;
                    WarningText.Text = "Визуальный файл не найден."; // текст ошибки
                    WarningText.Background = Brushes.LightGray;
                    WarningText.Visibility = Visibility.Visible; // показ текста ошибки
                    VisualImage.Visibility = Visibility.Collapsed; // скрытие фотки
                }
            }
        // ОТКАЗ-002: Общая обработка исключения (Exception ex) вместо специфического (например, UriFormatException), не позволяет корректно отобразить ошибку.
        catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при отображении визуала: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error); // Сообщение об ошибке (П. 5).
            }
        }

        // отображение плашки
        public void DisplayWarning(string message) // метод из главного окна вызывается при провале метрик
        {
            VisualImage.Source = null;
            VisualImage.Visibility = Visibility.Collapsed; // скрытие фотки

            WarningText.Text = message; // установка текста предупреждения
            WarningText.Background = Brushes.Red;
            WarningText.Visibility = Visibility.Visible; // отображение предупреждения
        }

        // обработка закрытия второго окна
        private void Window2_Closed(object sender, EventArgs e) // вызывается после закрытия окна, чтобы программа никак не реагировала
        {

        }
    }
}
