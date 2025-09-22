using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorythmsLab.Benchmark
{
    public class Point
    {
        public readonly double XAxis;
        public readonly double YAxis;
        public readonly double ZAxis;

        public Point(double xAxis, double yAxis, double zAxis = 0)
        {
            XAxis = xAxis;
            YAxis = yAxis;
            ZAxis = zAxis;
        }

        public override string ToString()
        {
            return $"{XAxis} {YAxis} {ZAxis}";
        }
    }
}
