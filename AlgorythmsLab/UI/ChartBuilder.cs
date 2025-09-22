using AlgorythmsLab.Benchmark;
using Plotly.NET;
using Plotly.NET.CSharp;
using Plotly.NET.LayoutObjects;
using System;
using System.Linq;
using Chart = Plotly.NET.CSharp.Chart;

namespace AlgorythmsLab.UI;

public class ChartBuilder
{
    public GenericChart Build2DLineChart(ChartData cd)
    {
        // Линия с маркерами для экспериментальных результатов
        var s1 = Chart
            .Scatter<double, double, string>(
                x: cd.EmpiricalResults.Select(p => p.XAxis),
                y: cd.EmpiricalResults.Select(p => p.YAxis),
                mode: Plotly.NET.StyleParam.Mode.Lines_Markers,
                Name: "Экспериментальные результаты",
                ShowLegend: true,
                LineColor: Color.fromHex("#000000"),
                LineWidth: 1.5,
                MarkerColor: Color.fromHex("#000000"),
                MarkerSymbol: StyleParam.MarkerSymbol.Circle);

        var s2 = Chart
            .Line<double, double, string>(
                cd.TheoreticalResults.Select(p => p.XAxis),
                cd.TheoreticalResults.Select(p => p.YAxis),
                Name: $"Аппроксимация на основе теоретических оценок ({cd.ApproximationFunction})",
                ShowLegend: true,
                LineColor: Color.fromHex("#f50000"),
                LineWidth: 3);

        return Plotly.NET.Chart.Combine([s1, s2])
            .WithTitle(cd.Title)
            .WithXAxisStyle(Title.init(cd.XAxisTitle))
            .WithYAxisStyle(Title.init(cd.YAxisTitle))
            .WithLayout(Layout.init<IConvertible>(
                PlotBGColor: Color.fromHex("#FFFFFF"),
                PaperBGColor: Color.fromHex("#FFFFFF")
            ))
            .WithXAxisStyle<IConvertible, IConvertible, IConvertible>(
                LineColor: Color.fromHex("#000000"),
                Mirror: StyleParam.Mirror.All,
                ShowLine: true,
                GridColor: Color.fromHex("#cccccc"),
                ShowGrid: true
            )
            .WithYAxisStyle<IConvertible, IConvertible, IConvertible>(
                LineColor: Color.fromHex("#000000"),
                Mirror: StyleParam.Mirror.All,
                ShowLine: true,
                GridColor: Color.fromHex("#cccccc"),
                ShowGrid: true
            );
    }

    public GenericChart Build3DSurfaceChart(ChartData cd)
    {
        var n = (int)Math.Sqrt(cd.EmpiricalResults.Count);
        var xs = Enumerable.Range(1, n).Select(x => (double)x).ToArray();

        var empiricalZs = new double[n][];
        for (var i = 0; i < n; i++)
        {
            empiricalZs[i] = new double[n];
            for (var j = 0; j < n; j++)
            {
                empiricalZs[i][j] = cd.EmpiricalResults[i * n + j].ZAxis;
            }
        }

        var s1 = Chart
            .Surface<double, double, double, string>(
                empiricalZs,
                xs,
                xs,
                Name: "Экспериментальные результаты",
                ShowLegend: true,
                Opacity: 0.3,
                ShowScale: false);

        var theoreticalZs = new double[n][];
        for (var i = 0; i < n; i++)
        {
            theoreticalZs[i] = new double[n];
            for (var j = 0; j < n; j++)
            {
                theoreticalZs[i][j] = cd.TheoreticalResults[i * n + j].ZAxis;
            }
        }

        var s2 = Chart
            .Surface<double, double, double, string>(
                theoreticalZs,
                xs,
                xs,
                Name: $"Аппроксимация на основе теоретических оценок ({cd.ApproximationFunction})",
                ShowLegend: true,
                Opacity: 0.5,
                ShowScale: false);

        return Plotly.NET.Chart.Combine([s1, s2])
            .WithTitle(cd.Title)
            .WithXAxisStyle(Title.init(cd.XAxisTitle))
            .WithYAxisStyle(Title.init(cd.YAxisTitle))
            .WithZAxisStyle(Title.init(cd.ZAxisTitle));
    }
}