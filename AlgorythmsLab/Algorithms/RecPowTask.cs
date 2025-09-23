using AlgorythmsLab.Benchmark;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorythmsLab.Algorithms
{
    public class RecPowTask(int[] data, int x) : ILogicalSteps
    {
        public int Steps { get; private set; }
        public void Run()
        {
            Steps = 0;
            int result = x;
            foreach (var e in data)
            {
                result = RecPow(result, e);
            }
        }
        private int RecPow(int x, int exponent)
        {
            int f;
            Steps++;
            if (exponent == 0)
            {
                f = 1;
                return f;
            }
            f = RecPow(x, exponent / 2);
            if (exponent % 2 == 1)
            {
                f = f * f * x;
            }
            else
            {
                f = f * f;
            }
            return f;
        }
    }
}
