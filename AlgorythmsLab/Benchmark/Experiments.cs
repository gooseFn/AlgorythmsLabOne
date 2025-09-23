using AlgorythmsLab.Algorithms;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorythmsLab.Benchmark
{
    public interface IFactory
    {
        ITask CreateTask(int[] data);
        string GetChartTitle();
        string GetXAxisTitle();
        string GetYAxisTitle();
        Func<double, double> GetApproxFunc();
        string GetApproxFuncTitle();
    }

    public class ConstantTaskFactory : IFactory
    {
        public ITask CreateTask(int[] data) => new ConstantTask(data);
        public string GetChartTitle() => "Постоянная функция";
        public string GetXAxisTitle() => "Размерность вектора v";
        public string GetYAxisTitle() => "Время (мс)";
        public Func<double, double> GetApproxFunc() => x => 1;
        public string GetApproxFuncTitle() => "const";
    }

    public class SummTaskFactory : IFactory
    {
        public ITask CreateTask(int[] data) => new SummTask(data);
        public string GetChartTitle() => "Cумма элементов";
        public string GetXAxisTitle() => "Размерность вектора v";
        public string GetYAxisTitle() => "Время (мс)";
        public Func<double, double> GetApproxFunc() => x => x;
        public string GetApproxFuncTitle() => "n";
    }

    public class MultiplyTaskFactory : IFactory
    {
        public ITask CreateTask(int[] data) => new MultiplyTask(data);
        public string GetChartTitle() => "Произведение элементов";
        public string GetXAxisTitle() => "Размерность вектора v";
        public string GetYAxisTitle() => "Время (мс)";
        public Func<double, double> GetApproxFunc() => x => x;
        public string GetApproxFuncTitle() => "n";
    }

    public class NaiveCalculationTaskFactory : IFactory
    {
        public ITask CreateTask(int[] data) => new NaiveCalculationTask(data);
        public string GetChartTitle() => "Наивное вычисление многослена";
        public string GetXAxisTitle() => "Размерность вектора v";
        public string GetYAxisTitle() => "Время (мс)";
        public Func<double, double> GetApproxFunc() => x => x;
        public string GetApproxFuncTitle() => "n";
    }

    public static class Experiments
    {
        private static readonly Random Rnd = new();

        private static ChartData BuildChartData2DWithDuration(
            int warmupCount,
            int repetitionsCount,
            IFactory factory,
            int dataSize)
        {
            var times = new List<Point>();
            var data = new List<int>();
            for (var i = 1; i <= dataSize; i++)
            {
                data.Add(Rnd.Next());

                var task = factory.CreateTask(data.ToArray());
                var time = Benchmark.MeasureDurationInMs(task, warmupCount, repetitionsCount);
                times.Add(new Point(i, time));
            }

            var approx = ComplexityApproximator.Approximate(times, factory.GetApproxFunc());

            return new ChartData(
                factory.GetChartTitle(),
                times,
                approx,
                factory.GetApproxFuncTitle(),
                factory.GetXAxisTitle(),
                factory.GetYAxisTitle()
            );
        }

        public static ChartData BuildChartDataForConstant(
            int warmupCount, int repetitionsCount, int dataSize)
        {
            var factory = new ConstantTaskFactory();
            return BuildChartData2DWithDuration(warmupCount, repetitionsCount, factory, dataSize);
        }

        public static ChartData BuildChartDataForSum(
            int warmupCount, int repetitionsCount, int dataSize)
        {
            var factory = new SummTaskFactory();
            return BuildChartData2DWithDuration(warmupCount, repetitionsCount, factory, dataSize);
        }

        public static ChartData BuildChartDataForMultiply(
            int warmupCount, int repetitionsCount, int dataSize)
        {
            var factory = new MultiplyTaskFactory();
            return BuildChartData2DWithDuration(warmupCount, repetitionsCount, factory, dataSize);
        }

        public static ChartData BuildChartDataForNaiveCalculation(
            int warmupCount, int repetitionsCount, int dataSize)
        {
            var factory = new NaiveCalculationTaskFactory();
            return BuildChartData2DWithDuration(warmupCount, repetitionsCount, factory, dataSize);
        }
    }
}
