using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorythmsLab.Benchmark
{
    public class ChartData
    {
        public string Title;
        public readonly string XAxisTitle;
        public readonly string YAxisTitle;
        public readonly string ZAxisTitle;
        public readonly IList<Point> EmpiricalResults;
        public readonly IList<Point> TheoreticalResults;
        public readonly string ApproximationFunction;

        public ChartData(string title, IList<Point> empiricalResults, IList<Point> theoreticalResults, string approximationFunction, string xAxisTitle, string yAxisTitle, string zAxisTitle = "")
        {
            Title = title;
            EmpiricalResults = empiricalResults;
            TheoreticalResults = theoreticalResults;
            ApproximationFunction = approximationFunction;
            XAxisTitle = xAxisTitle;
            YAxisTitle = yAxisTitle;
            ZAxisTitle = zAxisTitle;
        }
    }
}
