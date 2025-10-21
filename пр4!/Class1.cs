using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace PairClass
{
    internal class Pair
    {
        int first; //Первое число пары
        int second; //Второе число пары

        /// <summary>
        /// Возвращает первое число пары
        /// </summary>
        public int Firstnumber
        {
            get { return first; }

            set { first = value; }
        }

        /// <summary>
        /// Возвращает второе число пары
        /// </summary>
        public int Secondnumber
        {
            get { return second; }

            set { second = value; }
        }

        /// <summary>
        /// Конструктор класса Pair
        /// </summary>
        /// <param name="firstnumber" - Первое число пары></param>
        /// <param name="secondnumber" - Второе число пары></param>
        public Pair(int firstnumber, int secondnumber)
        {
            Firstnumber = firstnumber;
            Secondnumber = secondnumber;
        }

        /// <summary>
        /// Перегрузка оператора перемножения пар чисел
        /// </summary>
        /// <param name="_pair1" Первая пара чисел></param>
        /// <param name="_pair2" Вторая пара чисел></param>
        /// <returns>Возвращает одну перемноженную пару чисел</returns>
        public static Pair operator *(Pair _pair1, Pair _pair2)
        {
            Pair result = new Pair(0,0);
            result.Firstnumber = _pair1.Firstnumber * _pair2.Firstnumber;
            result.Secondnumber = _pair1.Secondnumber * _pair2.Secondnumber; ;
            return result;
        }
        /// <summary>
        /// Перегрузка оператора инкремента удвоения пары чисел
        /// </summary>
        /// <param name="pair"></param>
        /// <returns>Возвращает удвоенную пару чисел</returns>
        public static Pair operator ++(Pair pair)
        {
            pair.Firstnumber = pair.Firstnumber*2;
            pair.Secondnumber = pair.Secondnumber*2;
            return pair;
        }
    }
}
