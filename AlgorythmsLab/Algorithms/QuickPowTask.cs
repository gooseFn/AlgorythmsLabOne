using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorythmsLab.Algorithms
{
    public static class QuickPowTask
    {
        public static double QuickPow(double x, int n)
        {
            double c = x;
            int k = n;
            double f = 1;

            while (k != 0)
            {
                if (k % 2 == 1)
                {
                    f = f * c;
                }

                k = k / 2;
                c = c * c;
            }

            return f;
        }
    }
}
