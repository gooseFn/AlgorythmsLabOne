using AlgorythmsLab.Benchmark;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorythmsLab.Algorithms
{
    internal class FindAverageTask(int[] data) : ITask
    {
        public void Run()
        {
            double result;
            int sum = 0;

            foreach (int num in data)
            {
                sum += num;
            }

            result = (double)sum / data.Length;
        }
    }
}
