using AlgorythmsLab.Benchmark;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorythmsLab.Algorithms
{
    public class ConstantTask(int[] data) : ITask
    {
        public void Run()
        {
            var result = 1;
            GC.KeepAlive(result);
        }
    }
}
