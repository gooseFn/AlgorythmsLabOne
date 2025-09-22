using AlgorythmsLab.Benchmark;
using System;


namespace AlgorythmsLab.Algorithms
{
    public static class NaiveCalculationTask
    {
        static double Direct(int[] data)
        {
            double x = 1.5;
            double result = 0;

            for (int k = 0; k < data.Length; k++)
            {
                result += data[k] * Math.Pow(x, k);
            }

            return result;
        }
    }
}
