using System.Security.Cryptography.Xml;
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
using PairClass;
using RightAngledClass;

namespace пр6_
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
        int firstCatet;
        int secondCatet;
        RightAngled triangle = null;

        /// <summary>
        /// Кнопка нахождения гипотенузы прямоугольника
        /// </summary>
        private void btnHipo_Click(object sender, RoutedEventArgs e)
        {
            if (triangle != null)
            {
                double hipo = triangle.Hypotenuse;
                tbRezHipo.Text = hipo.ToString();
            }
            else MessageBox.Show("Введите числа и сохраните их с помощью кнопки");
        }

        /// <summary>
        /// Кнопка сохранения введенных пользователем чисел
        /// </summary>
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            bool f1, f2;
            f1 = Int32.TryParse(tbFirstCatet.Text, out firstCatet);
            f2 = Int32.TryParse(tbSecondCatet.Text, out secondCatet);
            if (f1 == true && f2 == true && firstCatet > 0 && secondCatet > 0 && firstCatet % 2 == 0 && secondCatet % 2 == 0)
            {
                triangle = new RightAngled(firstCatet, secondCatet);
            }
            else
            {
                MessageBox.Show("Введите целые четные положительные числа");
            }
        }

        /// <summary>
        /// Кнопка нахождения площади прямоугольного треугольника
        /// </summary>
        private void btnSquare_Click(object sender, RoutedEventArgs e)
        {
            if (triangle != null)
            {
                double S = triangle.Square();
                tbRezSquare.Text = S.ToString();
            }
            else MessageBox.Show("Введите числа и сохраните их с помощью кнопки");

        }

        /// <summary>
        /// Кнопка очищения всех полей программы
        /// </summary>
        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            tbFirstCatet.Clear();
            tbSecondCatet.Clear();
            tbRezHipo.Clear();
            tbRezSquare.Clear();
            triangle = null;
            int firstCatet = 0;
            int secondCatet = 0;
        }

        /// <summary>
        /// Кнопка информации о программе
        /// </summary>
        private void btnInfo_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Разработчик: Алехина Дарья \nГруппа: ИСП-31 \nПрактическая работа №6 \n  Использовать класс Pair (пара четных чисел). Определить производный класс треугольник RightAngled с полями-катетами. Определить методы вычисления гипотенузы и площади треугольника. ");
        }

        /// <summary>
        /// Кнопка выхода из программы
        /// </summary>
        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}