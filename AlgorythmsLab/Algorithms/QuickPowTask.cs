using AlgorythmsLab.Benchmark;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorythmsLab.Algorithms
{
    public class QuickPowTask(int[] data, int x) : ILogicalSteps
    {
        public int Steps { get; private set; }

        public void Run()
        {
            Steps = 0;
            var result = x;
            foreach (var e in data)
            {
                result = QuickPow(result, e);
            }
;        }

        private int QuickPow(int x, int exponent)
        {
            int c = x;
            int k = exponent;
            int result = 1;
            Steps += 3;

            while (k != 0)
            {
                Steps++;
                if (k % 2 == 1)
                {
                    result *= c;
                    Steps++;
                }
                c *= c;
                k /= 2;
                Steps += 2;
            }
            return result;
        }
    }
}