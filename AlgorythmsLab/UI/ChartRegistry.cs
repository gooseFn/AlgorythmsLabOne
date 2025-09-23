using System;
using System.Collections.Generic;
using AlgorythmsLab.Benchmark;
using Plotly.NET;
namespace AlgorythmsLab.UI;

public static class ChartRegistry
{
    private static readonly ChartBuilder Builder = new();

    public static Dictionary<string, Func<GenericChart>> All { get; } =
        new()
        {
            //["Const"] = () =>
            //{
            //    var chartData = Experiments.BuildChartDataForConstant(5, 5, 15000);
            //    var chart = Builder.Build2DLineChart(chartData);
            //    return chart;
            //},

            //["Summa"] = () =>
            //{
            //    var chartData = Experiments.BuildChartDataForSum(5, 5, 50000);
            //    var chart = Builder.Build2DLineChart(chartData);
            //    return chart;
            //},

            //["Multiply"] = () =>
            //{
            //    var chartData = Experiments.BuildChartDataForMultiply(5, 5, 50000);
            //    var chart = Builder.Build2DLineChart(chartData);
            //    return chart;
            //},

            //["Naive Calculation Polynom"] = () =>
            //{
            //    var chartData = Experiments.BuildChartDataForNaiveCalculation(5, 5, 20000);
            //    var chart = Builder.Build2DLineChart(chartData);
            //    return chart;
            //},

            //["Buble Sort"] = () =>
            //{
            //    var chartData = Experiments.BuildChartDataForBubleSort(5, 5, 3000);
            //    var chart = Builder.Build2DLineChart(chartData);
            //    return chart;
            //},

            //["Horner's Polynom"] = () =>
            //{
            //    var chartData = Experiments.BuildChartDataForHornerPolynom(5, 5, 5000);
            //    var chart = Builder.Build2DLineChart(chartData);
            //    return chart;
            //},

            //["Quick Sort"] = () =>
            //{
            //    var chartData = Experiments.BuildChartDataForQuickSort(5, 5, 5000);
            //    var chart = Builder.Build2DLineChart(chartData);
            //    return chart;
            //},

            //["Tim Sort"] = () =>
            //{
            //    var chartData = Experiments.BuildChartDataForTimSort(5, 5, 30000);
            //    var chart = Builder.Build2DLineChart(chartData);
            //    return chart;
            //},

            //["Simple Pow"] = () =>
            //{
            //    var chartData = Experiments.BuildChartDataForSimplePow(50000);
            //    var chart = Builder.Build2DLineChart(chartData);
            //    return chart;
            //},

            //["Rec Pow"] = () =>
            //{
            //    var chartData = Experiments.BuildChartDataForRecPow(50000);
            //    var chart = Builder.Build2DLineChart(chartData);
            //    return chart;
            //},

            //["Quick Pow"] = () =>
            //{
            //    var chartData = Experiments.BuildChartDataForQuickPow(50000);
            //    var chart = Builder.Build2DLineChart(chartData);
            //    return chart;
            //},

            //["Classic Quick Pow"] = () =>
            //{
            //    var chartData = Experiments.BuildChartDataForClassicQuickPow(50000);
            //    var chart = Builder.Build2DLineChart(chartData);
            //    return chart;
            //},

            ["Matrix Multiplictaion"] = () =>
            {
                var chartData = Experiments.BuildChartDataForMatrixMultiplication(5, 5, 40);
                var chart = Builder.Build3DSurfaceChart(chartData);
                return chart;
            }

            //["Find Average"] = () =>
            //{
            //    var chartData = Experiments.BuildChartDataForFindAverage(5, 5, 10000);
            //    var chart = Builder.Build2DLineChart(chartData);
            //    return chart;
            //},

            //["Balance of array"] = () =>
            //{
            //    var chartData = Experiments.BuildChartDataForMinPartitionDifference(5, 5, 10);
            //    var chart = Builder.Build2DLineChart(chartData);
            //    return chart;
            //},

            //["Parity"] = () =>
            //{
            //    var chartData = Experiments.BuildChartDataForGroupByParity(5, 5, 10000);
            //    var chart = Builder.Build2DLineChart(chartData);
            //    return chart;
            //},

            //["Smoothing Array"] = () =>
            //{
            //    var chartData = Experiments.BuildChartDataForSmoothArray(5, 5, 10000);
            //    var chart = Builder.Build2DLineChart(chartData);
            //    return chart;
            //},
        };
}