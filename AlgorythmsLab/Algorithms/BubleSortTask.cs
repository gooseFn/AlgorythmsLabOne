using AlgorythmsLab.Benchmark;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorythmsLab.Algorithms
{
    public class BubleSortTask(int[] data) : ITask
    {
        public void Run()
        {
            for (int i = 0; i < data.Length; i++)
            {
                for (int j = 0; j < data.Length - 1; j++)
                {
                    if (data[j] > data[j + 1])
                    {
                        (data[j + 1], data[j]) = (data[j], data[j + 1]);
                    }
                }
            }
        }
    }
}
