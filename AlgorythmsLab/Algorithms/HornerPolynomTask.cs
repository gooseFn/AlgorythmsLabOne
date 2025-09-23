using AlgorythmsLab.Benchmark;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorythmsLab.Algorithms
{
    public class HornerPolynomTask(int[] data) : ITask
    {
        public void Run()
        {
            double x = 1.5;
            var result = 0d;
            for (var i = data.Length - 1; i >= 0; i--)
            {
                result = result * x + data[i];
            }
        }
    }
}
