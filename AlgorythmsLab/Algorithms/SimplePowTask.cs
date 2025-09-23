using AlgorythmsLab.Benchmark;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorythmsLab.Algorithms
{
    public class SimplePowTask(int[] data, int x) : ILogicalSteps
    {
        public int Steps { get; private set; }

        public void Run()
        {
            int result = x;
            foreach (var e in data)
            {
                result = Pow(result, e);
            }
        }

        private int Pow(int x, int exponent)
        {
            int f = 1;
            int k = 0;

            while (k < exponent)
            {
                f = f * x;
                k = k + 1;
            }

            return f;
        }
    }
}
