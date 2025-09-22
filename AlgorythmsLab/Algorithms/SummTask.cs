using AlgorythmsLab.Benchmark;
using System;


namespace AlgorythmsLab.Algorithms
{
    public class SummTask(int[] data) : ITask
    {
        public void Run()
        {
            var result = 0;
            foreach (var item in data)
            {
                result += item;
            }
            GC.KeepAlive(result);
        }
    }
}
