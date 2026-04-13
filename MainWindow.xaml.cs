using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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

namespace sss
{
    public partial class MainWindow : Window
    {
        private const string ContentFilePath = "content.txt";

        private string _originalText; // начальный текст который будет использоваться для проверки
        private Window2 _visualForm; // ссылка на другое окно

        public MainWindow()
        {
            InitializeComponent();

            this.Closed += MainWindow_Closed; // подписка на событие для закрытия

            // расположение главного окна
            this.Left = 50;
            this.Top = 50;

            LoadContent(); // запуск метода для загрузки файла
        }

        // запуск второго окна после загрузки главного
        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LaunchVisualForm(); // вызывается после загрузки окна (через XAML)
        }

        // загрузка текста из файла
        private void LoadContent()
        {
            try // блок для обработки ошибок ввода-вывода
            {
                if (System.IO.File.Exists(ContentFilePath)) // проверка существования файла
                {
                    _originalText = System.IO.File.ReadAllText(ContentFilePath, Encoding.UTF8); // чтение текста начального
                }
                else
                {
                    // если файл не найден
                    _originalText = "Агат Логистик Нижний Новгород"; // текст который отобразится
                    System.IO.File.WriteAllText(ContentFilePath, _originalText, Encoding.UTF8); // создание файла
                }
                textBoxContent.Text = _originalText; // вывод текста в поле
            }
        // ОШИБКА-002: общая обработка исключения, не обрабатывает то, что нет права в доступе.
        catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке файла: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                _originalText = "";
                textBoxContent.Text = "Не удалось загрузить или создать файл content.txt.";
            }
        }

        // запуск второго окна
        private void LaunchVisualForm()
        {
            _visualForm = new Window2(this); // для второго окна экземпляр

            // когда главное окно уже показано
            if (this.IsLoaded) // проверка, что главное окно загружено
            {
                _visualForm.Owner = this; // установка текущего окна как главного (owner - окно владелец)
            }

            // расположение второго окна правее главного
            _visualForm.Left = this.Left + this.Width + 20;
            _visualForm.Top = this.Top;

            _visualForm.Show(); // отображение второго окна
        }

        // обработка закрытия главного окна
        private void MainWindow_Closed(object sender, EventArgs e)
        {
            // ОТКАЗ-001: преднамеренно удалена проверка _visualForm.IsLoaded, что приводит к сбою при быстром закрытии.
            // ИЗЪЯН-002: высокая связанность. главное окно напрямую управляет вторым окном.
            if (_visualForm != null /*&& _visualForm.IsLoaded*/) // открыто ли второе окно
            {
                _visualForm.MainFormClosing = true; // установка флага, что закрытие произошло главным окном

                MessageBox.Show("Ошибка доступа к изображению/видео. Для попытки восстановления доступа, пожалуйста, откройте текстовое описание.",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);

                _visualForm.Close(); // закрытие второго окна
            }

        }

        // обработчик кнопки сохранения
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string newText = textBoxContent.Text; // получение нового текста

            bool isLengthValid = CheckLengthMetric(newText); // вызов проверки длины, первая метрика
            bool isLanguageValid = CheckLanguageMetric(newText); // вызов проверки языка, вторая метрика

            if (isLengthValid && isLanguageValid) // если обе метрики пройдены
            {
                try // обработки ошибок записи файла
                {
                    System.IO.File.WriteAllText(ContentFilePath, newText, Encoding.UTF8); // сохранение нового текста в файл
                    _originalText = newText; // обновление первого текста (исходного) для будущих проверок

                    if (_visualForm != null && _visualForm.IsLoaded)
                    {
                        _visualForm.DisplayVisualContent("visual.jpg"); // показываем снова фотку, плашку убираем
                    }

                    MessageBox.Show("Текст успешно сохранен и прошел проверку.", "Сохранение", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            // ОШИБКА-001: используется общее исключение вместо IOException.
            catch (Exception ex)
                {
                    MessageBox.Show($"Критическая ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else // если обе метрики не пройдены
            {
                // не успех
                string warningMessage = "Описание объекта не соответствует визуальной информации, и требуется обратиться за уточнением к администратору ИС."; // Текст для "плашки".

                if (_visualForm != null && _visualForm.IsLoaded)
                {
                    _visualForm.DisplayWarning(warningMessage); // если окно открыто, показываем плашку
                }
                else
                {
                    // второе окно закрыто, показываем уведомление
                    MessageBox.Show(warningMessage, "Внимание: Нарушение Метрик", MessageBoxButton.OK, MessageBoxImage.Warning);
                }

                MessageBox.Show("Сохранение НЕ произошло. Текст не прошел проверку.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // проверка длины текста, метрика первая
        private bool CheckLengthMetric(string newText)
        {
            // ИЗЪЯН-001: позволяет сохранить пустую строку (0 символов).
            if (string.IsNullOrEmpty(_originalText)) return true; // исключение, если начальный текст пуст, считается пройденным

            int originalLength = _originalText.Length; // длина начального текста
            int newLength = newText.Length; // длина нового текста

            // ДЕФЕКТ-002: использование чисел с плавающей запятой для расчёта границ длины, что приводит к неточности из-за округления
            double lowerBound = originalLength * 0.9; // -10%
            double upperBound = originalLength * 1.1; // +10%

            return newLength >= lowerBound && newLength <= upperBound; // входит ли в диапазон
        }

        // проверка символов языка
        private bool CheckLanguageMetric(string newText)
        {
            foreach (char c in newText) // посимвольный проходим новый текст
            {
                bool isEnglish = (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z'); // проверка английского
                // ДЕФЕКТ-001: пропущены символы Ё/ё в списке разрешённых русских символов
                bool isRussian = (c >= 'А' && c <= 'Я') || (c >= 'а' && c <= 'я'); // проверка русского
                bool isCommon = char.IsDigit(c) || char.IsWhiteSpace(c) || char.IsPunctuation(c) || char.IsSymbol(c); // проверка общего

                if (!(isEnglish || isRussian || isCommon)) // если символ не относится ни туда, ни сюда
                {
                    return false; // провал
                }
            }
            return true; // победа, если все символы нормальные
        }
    }
}
