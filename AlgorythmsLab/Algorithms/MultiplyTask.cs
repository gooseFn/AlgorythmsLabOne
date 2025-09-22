using AlgorythmsLab.Benchmark;
using System;

namespace AlgorythmsLab.Algorithms;

public class MultiplyTask(int[] data) : ITask
{
    public void Run()
    {
        var result = 1;
        foreach (var i in data)
        {
            result *= i;
        }

        GC.KeepAlive(result);
    }
}