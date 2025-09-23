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
            var result = 1;
            var k = 0;
            Steps += 2;

            for (; ; )
            {
                Steps++;
                if (k < exponent)
                {
                    result *= x;
                    k++;
                    Steps += 2;
                }
                else
                {
                    break;
                }
            }

            return result;
        }
    }
}
