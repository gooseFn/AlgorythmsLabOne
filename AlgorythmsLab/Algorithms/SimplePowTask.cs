using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorythmsLab.Algorithms
{
    public static class SimplePowTask
    {
        public static double Pow(double x, int n)
        {
            double f = 1;
            int k = 0;

            while (k < n)
            {
                f = f * x;
                k = k + 1;
            }

            return f;
        }
    }
}
