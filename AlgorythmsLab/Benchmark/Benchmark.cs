using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorythmsLab.Benchmark
{
    public static class Benchmark
    {
        public static double MeasureDurationInMs(ITask task, int repetitionCount, int warmupCount)
        {
            for (var i = 0; i < warmupCount; i++)
                task.Run(); // "прогревочный" вызов, чтобы заставить JIT скомпилировать код задачи

            GC.Collect();                   // Эти две строчки нужны, чтобы уменьшить вероятность того,
            GC.WaitForPendingFinalizers();  // что Garbadge Collector вызовется в середине измерений
            GC.Collect();                   // и как-то повлияет на них.
            var stopwatch = Stopwatch.StartNew();
            for (var i = 0; i < repetitionCount; i++)
                task.Run();
            stopwatch.Stop();
            return stopwatch.Elapsed.TotalMilliseconds / repetitionCount;
        }

        public static int MeasureStepsCount<T>(T task) where T : ITask, ILogicalSteps
        {
            task.Run();
            return task.Steps;
        }
    }
}
