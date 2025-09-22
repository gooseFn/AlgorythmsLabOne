using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorythmsLab.Algorithms
{
    public static class RecPowTask
    {
        public static double RecPow(double x, int n)
        {
            // Базовый случай: x^0 = 1
            if (n == 0)
                return 1;

            // Рекурсивный вызов для n/2
            double f = RecPow(x, n / 2);
            f = f * f;

            // Если степень нечетная, умножаем на x
            if (n % 2 == 1)
                f = f * x;

            return f;
        }
    }
}
