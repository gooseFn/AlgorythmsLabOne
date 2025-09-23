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

    public interface IStepsFactory
    {
        ILogicalSteps CreateTask(int[] data, int x);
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

    public class BubleSortTaskFactory : IFactory
    {
        public ITask CreateTask(int[] data) => new BubleSortTask(data);
        public string GetChartTitle() => "Алгоритм сортировки пузырьком";
        public string GetXAxisTitle() => "Размерность вектора v";
        public string GetYAxisTitle() => "Время (мс)";
        public Func<double, double> GetApproxFunc() => x => x * x;
        public string GetApproxFuncTitle() => "n^2";
    }

    public class HornerPolynomTaskFactory : IFactory
    {
        public ITask CreateTask(int[] data) => new HornerPolynomTask(data);
        public string GetChartTitle() => "Вычисление многочлена методом Горнера";
        public string GetXAxisTitle() => "Размерность вектора v";
        public string GetYAxisTitle() => "Время (мс)";
        public Func<double, double> GetApproxFunc() => x => x;
        public string GetApproxFuncTitle() => "n";
    }

    public class QuickSortTaskFactory : IFactory
    {
        public ITask CreateTask(int[] data) => new QuickSortTask(data);
        public string GetChartTitle() => "Быстрая сортировка";
        public string GetXAxisTitle() => "Размерность вектора v";
        public string GetYAxisTitle() => "Время (мс)";
        public Func<double, double> GetApproxFunc() => x => x * x;
        public string GetApproxFuncTitle() => "n*n";
    }

    public class TimSortTaskFactory : IFactory
    {
        public ITask CreateTask(int[] data) => new TimSortTask(data);
        public string GetChartTitle() => "Гибридная сортировка";
        public string GetXAxisTitle() => "Размерность вектора v";
        public string GetYAxisTitle() => "Время (мс)";
        public Func<double, double> GetApproxFunc() => x => Math.Log(x) * x;
        public string GetApproxFuncTitle() => "log(n)*n";
    }

    public class SimplePowTaskFactory : IStepsFactory
    {
        public ILogicalSteps CreateTask(int[] data, int x) => new SimplePowTask(data, x);
        public string GetChartTitle() => "Возведение в степень (простой алгоритм)";
        public string GetXAxisTitle() => "Размерность вектора v";
        public string GetYAxisTitle() => "Шаги";
        public Func<double, double> GetApproxFunc() => x => x;
        public string GetApproxFuncTitle() => "n";
    }

    public class RecPowTaskFactory : IStepsFactory
    {
        public ILogicalSteps CreateTask(int[] data, int x) => new RecPowTask(data, x);
        public string GetChartTitle() => "Возведение в степень (рекурсивный алгоритм)";
        public string GetXAxisTitle() => "Показатель степени";
        public string GetYAxisTitle() => "Шаги";
        public Func<double, double> GetApproxFunc() => x => Math.Log(x);
        public string GetApproxFuncTitle() => "log(n)";
    }

    public class QuickPowTaskFactory : IStepsFactory
    {
        public ILogicalSteps CreateTask(int[] data, int x) => new QuickPowTask(data, x);
        public string GetChartTitle() => "Возведение в степень (быстрый алгоритм)";
        public string GetXAxisTitle() => "Показатель степени";
        public string GetYAxisTitle() => "Шаги";
        public Func<double, double> GetApproxFunc() => x => Math.Log(x);
        public string GetApproxFuncTitle() => "log(n)";
    }

    public class ClassicQuickPowTaskFactory : IStepsFactory
    {
        public ILogicalSteps CreateTask(int[] data, int x) => new ClassicQuickPowTask(data, x);
        public string GetChartTitle() => "Возведение в степень (классический быстрый алгоритм)";
        public string GetXAxisTitle() => "Показатель степени";
        public string GetYAxisTitle() => "Шаги";
        public Func<double, double> GetApproxFunc() => x => Math.Log(x);
        public string GetApproxFuncTitle() => "log(n)";
    }
    public class FindAverageTaskFactory : IFactory
    {
        public ITask CreateTask(int[] data) => new FindAverageTask(data);
        public string GetChartTitle() => "Нахождение Среднего Арифметического";
        public string GetXAxisTitle() => "Размерность вектора v";
        public string GetYAxisTitle() => "Время (мс)";
        public Func<double, double> GetApproxFunc() => x => x;
        public string GetApproxFuncTitle() => "n";
    }

    public class MinPartitionDifferenceTaskFactory : IFactory
    {
        public ITask CreateTask(int[] data) => new MinPartitionDifferenceTask(data);
        public string GetChartTitle() => "Баллансировка Массива";
        public string GetXAxisTitle() => "Размерность вектора v";
        public string GetYAxisTitle() => "Время (мс)";
        public Func<double, double> GetApproxFunc() => x => x;
        public string GetApproxFuncTitle() => "n";
    }

    public class GroupByParityTaskFactory : IFactory
    {
        public ITask CreateTask(int[] data) => new GroupByParityTask(data);
        public string GetChartTitle() => "Чётность нечётность";
        public string GetXAxisTitle() => "Размерность вектора v";
        public string GetYAxisTitle() => "Время (мс)";
        public Func<double, double> GetApproxFunc() => x => x;
        public string GetApproxFuncTitle() => "n";
    }

    public class SmoothArrayTaskFactory : IFactory
    {
        public ITask CreateTask(int[] data) => new SmoothArrayTask(data);
        public string GetChartTitle() => "Сглаживание Массива";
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

        private static ChartData BuildChartData2DWithSteps(IStepsFactory factory, int dataSize)
        {
            var steps = new List<Point>();
            var baseNumber = 2;

            for (var i = 0; i < dataSize; i++)
            {
                var currentExponent = new int[] { i };

                var task = factory.CreateTask(currentExponent, baseNumber);
                var stepCount = Benchmark.MeasureStepsCount(task);
                steps.Add(new Point(i, stepCount));
            }

            var approx = ComplexityApproximator.Approximate(steps, factory.GetApproxFunc());

            return new ChartData(
                factory.GetChartTitle(),
                steps,
                approx,
                factory.GetApproxFuncTitle(),
                factory.GetXAxisTitle(),
                factory.GetYAxisTitle()
            );
        }

        public static ChartData BuildChartDataForMatrixMultiplication(
    int warmupCount, int repetitionsCount, int dataSize)
        {
            var times = new List<Point>();

            for (var n = 1; n <= dataSize; n++)
            {
                for (var m = 1; m <= dataSize; m++)
                {
                    var data1 = new int[n, m];
                    var data2 = new int[m, n];
                    for (var i = 0; i < n; i++)
                    {
                        for (var j = 0; j < m; j++)
                        {
                            var val = Rnd.Next();
                            data1[i, j] = val;
                            data2[j, i] = val;
                        }
                    }

                    var task = new MatrixMultiplicationTask(new Matrix(data1), new Matrix(data2));
                    var time = Benchmark.MeasureDurationInMs(task, repetitionsCount, warmupCount);
                    times.Add(new Point(n, m, time));
                }
            }

            var approx = ComplexityApproximator.Approximate2D(times, (x, y) => x * x * y);

            return new ChartData(
                "Матричное произведение",
                times,
                approx,
                "n^2*m",
                "Размер n",
                "Размер m",
                "Время (мс)"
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

        public static ChartData BuildChartDataForBubleSort(
            int warmupCount, int repetitionsCount, int dataSize)
        {
            var factory = new BubleSortTaskFactory();
            return BuildChartData2DWithDuration(warmupCount, repetitionsCount, factory, dataSize);
        }

        public static ChartData BuildChartDataForHornerPolynom(
            int warmupCount, int repetitionsCount, int dataSize)
        {
            var factory = new HornerPolynomTaskFactory();
            return BuildChartData2DWithDuration(warmupCount, repetitionsCount, factory, dataSize);
        }

        public static ChartData BuildChartDataForQuickSort(
            int warmupCount, int repetitionsCount, int dataSize)
        {
            var factory = new QuickSortTaskFactory();
            return BuildChartData2DWithDuration(warmupCount, repetitionsCount, factory, dataSize);
        }

        public static ChartData BuildChartDataForTimSort(
            int warmupCount, int repetitionsCount, int dataSize)
        {
            var factory = new TimSortTaskFactory();
            return BuildChartData2DWithDuration(warmupCount, repetitionsCount, factory, dataSize);
        }

        public static ChartData BuildChartDataForSimplePow(int dataSize)
        {
            var factory = new SimplePowTaskFactory();
            return BuildChartData2DWithSteps(factory, dataSize);
        }

        public static ChartData BuildChartDataForRecPow(int dataSize)
        {
            var factory = new RecPowTaskFactory();
            return BuildChartData2DWithSteps(factory, dataSize);
        }

        public static ChartData BuildChartDataForQuickPow(int dataSize)
        {
            var factory = new QuickPowTaskFactory();
            return BuildChartData2DWithSteps(factory, dataSize);
        }

        public static ChartData BuildChartDataForClassicQuickPow(int dataSize)
        {
            var factory = new ClassicQuickPowTaskFactory();
            return BuildChartData2DWithSteps(factory, dataSize);
        }
        public static ChartData BuildChartDataForFindAverage(
    int warmupCount, int repetitionsCount, int dataSize)
        {
            var factory = new FindAverageTaskFactory();
            return BuildChartData2DWithDuration(warmupCount, repetitionsCount, factory, dataSize);
        }

        public static ChartData BuildChartDataForMinPartitionDifference(
            int warmupCount, int repetitionsCount, int dataSize)
        {
            var factory = new MinPartitionDifferenceTaskFactory();
            return BuildChartData2DWithDuration(warmupCount, repetitionsCount, factory, dataSize);
        }

        public static ChartData BuildChartDataForGroupByParity(
            int warmupCount, int repetitionsCount, int dataSize)
        {
            var factory = new GroupByParityTaskFactory();
            return BuildChartData2DWithDuration(warmupCount, repetitionsCount, factory, dataSize);
        }

        public static ChartData BuildChartDataForSmoothArray(
            int warmupCount, int repetitionsCount, int dataSize)
        {
            var factory = new SmoothArrayTaskFactory();
            return BuildChartData2DWithDuration(warmupCount, repetitionsCount, factory, dataSize);
        }
    }
}