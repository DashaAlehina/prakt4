using System;
using System.Collections.Generic;
using System.Linq;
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
        /// Перемножение двух пар чисел
        /// </summary>
        /// <param name="pair1" - Первая пара чисел></param>
        /// <param name="pair2" - Вторая пара чисел></param>
        /// <returns></returns>
        public Pair Mult(Pair pair1, Pair pair2)
        {
            int result1 = pair1.Firstnumber * pair2.Firstnumber;
            int result2 = pair1.Secondnumber * pair2.Secondnumber;
            Pair result = new Pair(result1, result2);
            return result;
        }
        
        /// <summary>
        /// Удваивает числа пары
        /// </summary>
        /// <param name="oldPair"></param>
        /// <returns></returns>
        public Pair DoublingUp(Pair oldPair)
        {
            int a = oldPair.Firstnumber;
            int b = oldPair.Secondnumber;
            first = a * 2;
            second = b * 2;
            Pair newPair = new Pair(first, second);
            return newPair;
        }
    }
}
