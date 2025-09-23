using AlgorythmsLab.Benchmark;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorythmsLab.Algorithms
{
    public class GroupByParityTask(int[] data) : ITask
    {
        public void Run()
        {
            int evenIndex = 0;
            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] % 2 == 0)
                {
                    int temp = data[i];
                    data[i] = data[evenIndex];
                    data[evenIndex] = temp;
                    evenIndex++;
                }
            }
        }
    }
}
