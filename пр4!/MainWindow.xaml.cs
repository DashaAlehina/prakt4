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

namespace пр5_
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

        Pair pair1;
        Pair pair2;
        int a, b, c, d;
        bool f1, f2, f3, f4;

        //Перемножение пар
        private void btnMult_Click(object sender, RoutedEventArgs e)
        {
            
            if (pair1 != null && pair2 != null)
            {
                Pair pairRez = new Pair(0,0);
                pairRez = pair1 * pair2;
                tbRez1.Text = pairRez.Firstnumber.ToString();
                tbRez2.Text = pairRez.Secondnumber.ToString(); 
            }
            else MessageBox.Show("Заполните пары числами или нажмите кнопку 'Сохранить числа'");
        }


        private void btnSavePairs_Click(object sender, RoutedEventArgs e)
        {
            f1 = Int32.TryParse(tbA.Text, out a);
            f2 = Int32.TryParse(tbB.Text, out b);
            f3 = Int32.TryParse(tbC.Text, out c);
            f4 = Int32.TryParse(tbD.Text, out d);
            if (f1 == true && f2 == true && f3 == true && f4 == true)
            {
                if (a % 2 == 0 && b % 2 == 0 && c % 2 == 0 && d % 2 == 0)
                {
                    pair1 = new Pair(a, b);
                    pair2 = new Pair(c, d);
                }
                else MessageBox.Show("Введите все четные числа");
            }
            else
            {
                MessageBox.Show("Введите числа пар");
            }
        }

        //Удвоение чисел первой пары
        private void btnDoubleFirst_Click(object sender, RoutedEventArgs e)
        {
            if (f1 == true && f2 == true && pair1 != null)
            {
                pair1++;
                tbA.Text = pair1.Firstnumber.ToString();
                tbB.Text = pair1.Secondnumber.ToString();
            }
            else MessageBox.Show("Введите первую пару чисел или нажмите кнопку 'Сохранить числа'");
        }

        //Удвоение чисел второй пары
        private void btnDoubleSecond_Click(object sender, RoutedEventArgs e)
        {
            if (f3 == true && f4 == true && pair2 != null)
            {
                pair2++;
                tbC.Text = pair2.Firstnumber.ToString();
                tbD.Text = pair2.Secondnumber.ToString();
            }
            else MessageBox.Show("Введите вторую пару чисел или нажмите кнопку 'Сохранить числа'");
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
            pair1 = null;
            pair2 = null;
        }

        //Кнопка выхода из программы
        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        //Кнопка информации о программе
        private void btnInfo_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Разработчик: Алехина Дарья \nГруппа: ИСП-31 \nПрактическая работа №4 \n Использовать класс Pair (пара четных чисел). Разработать операцию перемножения пар (а, b) * (с, d) = (а * c, b * d). Разработать операцию инкремента для удвоения пары чисел. ");
        }

        
    }
}