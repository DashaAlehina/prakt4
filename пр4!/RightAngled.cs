using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PairClass;

namespace RightAngledClass
{
    internal class RightAngled : Pair
    {
        double _hypotenuse;
        /// <summary>
        /// Возвращает гипотенузу прямоугольного треугольника
        /// </summary>
        public double Hypotenuse 
        {
            get {return _hypotenuse; }
            set { _hypotenuse = value; } 
        }

        /// <summary>
        /// Конструктор класса RightAngled
        /// </summary>
        /// <param name="firstCatet">Первый катет прямоугольного треугольника</param>
        /// <param name="secondCatet">Второй катет прямоугольного треугольника</param>
        public RightAngled (int firstCatet, int secondCatet): base (firstCatet, secondCatet)
        {
            Hypotenuse = Math.Sqrt(firstCatet*firstCatet + secondCatet*secondCatet);
        }

        /// <summary>
        /// Метод нахождения площади прямоугольного треугольника
        /// </summary>
        /// <returns>Возвращает s - площадь прямоугольного треугольника</returns>
        public double Square()
        {
            double s = 0.5 * Firstnumber * Secondnumber;
            return s;
        }
    }
}
