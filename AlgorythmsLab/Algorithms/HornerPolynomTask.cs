using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorythmsLab.Algorithms
{
    public static class HornerPolynomTask
    {
        public static double Run(int[] coefficients)
        {
            double x = 1.5;
            var result = 0d;
            for (var i = coefficients.Length - 1; i >= 0; i--)
            {
                result = result * x + coefficients[i];
            }
            return result;
        }
    }
}
