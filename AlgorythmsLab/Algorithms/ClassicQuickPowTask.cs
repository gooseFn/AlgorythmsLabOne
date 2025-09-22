using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorythmsLab.Algorithms
{
    internal class ClassicQuickPowTask
    {
        public static double QuickPow1(double x, int n)
        {
            double c = x;
            double f = 1;
            int k = n;

            while (k != 0)
            {
                if (k % 2 == 0)
                {
                    c = c * c;
                    k = k / 2;
                }
                else
                {
                    f = f * c;
                    k = k - 1;
                }
            }

            return f;
        }
    }
}
