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

namespace пр4_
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

        //Перемножение пар
        private void btnMult_Click(object sender, RoutedEventArgs e)
        {
            int a, b, c, d;
            bool f1, f2, f3, f4;
            f1 = Int32.TryParse(tbA.Text, out a);
            f2 = Int32.TryParse(tbB.Text, out b);
            f3 = Int32.TryParse(tbC.Text, out c);
            f4 = Int32.TryParse(tbD.Text, out d);
            if (f1 == true &&  f2 == true && f3 == true && f4 == true)
            {
                Pair _pair1 = new Pair(a, b);
                Pair _pair2 = new Pair(c, d);
                Pair pairRez = new Pair(0,0);
                pairRez = pairRez.Mult(_pair1, _pair2);
                tbRez1.Text = pairRez.Firstnumber.ToString();
                tbRez2.Text = pairRez.Secondnumber.ToString(); 
            }
            else MessageBox.Show("Введите заполните пары числами");
        }

        //Удвоение чисел первой пары
        private void btnDoubleFirst_Click(object sender, RoutedEventArgs e)
        {
            int a, b;
            bool f1, f2;
            f1 = Int32.TryParse(tbA.Text, out a);
            f2 = Int32.TryParse(tbB.Text, out b);
            if (f1 == true && f2 == true)
            {
                Pair pair1 = new Pair(a, b);
                pair1 = pair1.DoublingUp(pair1);
                tbA.Text = pair1.Firstnumber.ToString();
                tbB.Text = pair1.Secondnumber.ToString();
            }
            else MessageBox.Show("Введите первую пару чисел");
        }

        //Удвоение чисел второй пары
        private void btnDoubleSecond_Click(object sender, RoutedEventArgs e)
        {
            int c, d;
            bool f3, f4;
            f3 = Int32.TryParse(tbC.Text, out c);
            f4 = Int32.TryParse(tbD.Text, out d);
            if (f3 == true && f4 == true)
            {
                Pair pair2 = new Pair(c, d);
                pair2 = pair2.DoublingUp(pair2);
                tbC.Text = pair2.Firstnumber.ToString();
                tbD.Text = pair2.Secondnumber.ToString();
            }
            else MessageBox.Show("Введите вторую пару чисел");
        }

        //Кнопка очищения всех полей
        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            tbA.Clear();
            tbB.Clear();
            tbC.Clear();
            tbD.Clear();
            tbRez1.Clear();
            tbRez2.Clear();
        }

        //Кнопка выхода из программы
        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        //Кнопка информации о программе
        private void btnInfo_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Разработчик: Алехина Дарья \nГруппа: ИСП-31 \nПрактическая работа №4 \n Создать класс Pair (пара четных чисел). Создать необходимые методы и свойства. Определить метод перемножения пар (а, b) * (с, d) = (а * c, b * d). Создать перегруженный метод для удвоения пары чисел.");
        }
    }
}