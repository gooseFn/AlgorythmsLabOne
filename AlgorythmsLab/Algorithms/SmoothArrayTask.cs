using AlgorythmsLab.Benchmark;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorythmsLab.Algorithms
{
    internal class SmoothArrayTask(int[] data) : ITask
    {
        public void Run()
        {
            double[] result = new double[data.Length];
            for (int i = 0; i < data.Length; i++)
            {
                double sum = data[i];
                int count = 1;
                if (i > 0) { sum += data[i - 1]; count++; }
                if (i < data.Length - 1) { sum += data[i + 1]; count++; }
                result[i] = sum / count;
            }
        }
    }
}
