using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace RPM11_RegVir
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // ================= ЗАДАЧА 1 =================
        private void btnNajti1_Click(object sender, RoutedEventArgs e)
        {
            string stroka = tbStroka1.Text;

            // Шаблон: \b - граница слова, a - буква, \d* - НОЛЬ или более цифр, a - буква, \b - граница.
            // Звездочка (*) означает "любое количество" (включая ноль). 
            // Поэтому найдутся и "a1a" и "aba" (где цифр 0).
            string shablon = @"\ba\d*a\b";

            Regex reg = new Regex(shablon);
            MatchCollection sovpadeniya = reg.Matches(stroka);

            lbRezultat1.ItemsSource = null;

            if (sovpadeniya.Count > 0)
            {
                object[] massiv = new object[sovpadeniya.Count];
                sovpadeniya.CopyTo(massiv, 0);
                lbRezultat1.ItemsSource = massiv;
            }
            else
            {
                MessageBox.Show("Задача 1: Совпадений не найдено", "Результат");
            }
        }

        // ================= ЗАДАЧА 2 =================
        private void btnNajti2_Click(object sender, RoutedEventArgs e)
        {
            string stroka = tbStroka2.Text;

            // Шаблон: \ba - начинается с 'a'. 
            // [^ex] - ОДИН любой символ, КРОМЕ 'e' и 'x' (квадратные скобки с ^ означают отрицание).
            // a\b - заканчивается на 'a'.
            string shablon = @"\ba[^ex]a\b";

            Regex reg = new Regex(shablon);
            MatchCollection sovpadeniya = reg.Matches(stroka);

            lbRezultat2.ItemsSource = null;

            if (sovpadeniya.Count > 0)
            {
                object[] massiv = new object[sovpadeniya.Count];
                sovpadeniya.CopyTo(massiv, 0);
                lbRezultat2.ItemsSource = massiv;
            }
            else
            {
                MessageBox.Show("Задача 2: Совпадений не найдено", "Результат");
            }
        }

        // Обработчик меню "Выход"
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        // Обработчик меню "О программе"
        private void Infa_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Практическая работа №11\nВариант 12\nРазработал: [Ваше ФИО]\nЗадание: Регулярные выражения (2 задачи).", "О программе");
        }
    }
}