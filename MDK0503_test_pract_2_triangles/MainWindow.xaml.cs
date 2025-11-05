using System.Windows;

namespace MDK0503_test_pract_2_triangles
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void CheckButton_Click(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(SideA.Text, out double a) ||
                !double.TryParse(SideB.Text, out double b) ||
                !double.TryParse(SideC.Text, out double c))
            {
                MessageBox.Show("Пожалуйста, введите корректные числа.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (a <= 0 || b <= 0 || c <= 0)
            {
                MessageBox.Show("Длины сторон должны быть положительными числами.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (a + b <= c || a + c <= b || b + c <= a)
            {
                ResultText.Text = "Треугольник с такими сторонами не существует.";
                ShowResult();
                return;
            }

            string type;
            if (a == b && b == c)
            {
                type = "равносторонний";
            }
            else if (a == b || b == c || a == c)
            {
                type = "равнобедренный";
            }
            else
            {
                type = "разносторонний";
            }

            ResultText.Text = $"Полученный треугольник — {type}.";
            ShowResult();
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            SideA.Clear();
            SideB.Clear();
            SideC.Clear();
            ResultText.Visibility = Visibility.Collapsed;
            ResetButton.Visibility = Visibility.Collapsed;
            CheckButton.IsEnabled = true;
        }

        private void ShowResult()
        {
            ResultText.Visibility = Visibility.Visible;
            ResetButton.Visibility = Visibility.Visible;
            CheckButton.IsEnabled = false;
        }
    }   
}
