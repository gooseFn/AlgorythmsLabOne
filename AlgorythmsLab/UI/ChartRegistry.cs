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
            ["Const"] = () =>
            {
                var chartData = Experiments.BuildChartDataForConstant(5, 5, 1000);
                var chart = Builder.Build2DLineChart(chartData);
                return chart;
            },

            ["Summa"] = () =>
            {
                var chartData = Experiments.BuildChartDataForSum(5, 5, 1000);
                var chart = Builder.Build2DLineChart(chartData);
                return chart;
            },

            ["Multiply"] = () =>
            {
                var chartData = Experiments.BuildChartDataForMultiply(5, 5, 1000);
                var chart = Builder.Build2DLineChart(chartData);
                return chart;
            },

            ["Naive Calculation Polynom"] = () =>
            {
                var chartData = Experiments.BuildChartDataForNaiveCalculation(5, 5, 1000);
                var chart = Builder.Build2DLineChart(chartData);
                return chart;
            }
        };
}