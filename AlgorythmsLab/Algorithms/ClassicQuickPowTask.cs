using AlgorythmsLab.Benchmark;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorythmsLab.Algorithms
{
    public class ClassicQuickPowTask(int[] data, int x) : ILogicalSteps
    {
        public int Steps { get; private set; }
        public void Run()
        {
            Steps = 0;
            int result = x;
            foreach (var e in data)
            {
                result = QuickPow1(result, e);
            }
        }
        private int QuickPow1(int x, int exponent)
        {
            int c = x;
            int f = 1;
            int k = exponent;
            Steps += 3;
            while (k != 0)
            {
                Steps += 2;
                if (k % 2 == 0)
                {
                    c = c * c;
                    k = k / 2;
                    Steps += 2;
                }
                else
                {
                    f = f * c;
                    k = k - 1;
                    Steps += 2;
                }
            }
            return f;
        }
    }
}