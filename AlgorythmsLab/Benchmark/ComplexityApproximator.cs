using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorythmsLab.Benchmark
{
    public static class ComplexityApproximator
    {
        private readonly record struct FitResult(string Name, double Scale, double R2);

        public static List<Point> Approximate(
            IEnumerable<Point> data,
            Func<double, double> func)
        {
            if (data is null) throw new ArgumentNullException(nameof(data));

            var pts = data.ToArray();
            if (pts.Length == 0) throw new ArgumentException("Пустые данные.", nameof(data));

            var xs = new double[pts.Length];
            var ys = new double[pts.Length];
            for (var i = 0; i < pts.Length; i++)
            {
                xs[i] = pts[i].XAxis;
                ys[i] = pts[i].YAxis;
            }

            var fvals = new double[pts.Length];
            for (var i = 0; i < pts.Length; i++)
            {
                var v = func(xs[i]);
                if (double.IsNaN(v) || double.IsInfinity(v)) v = 0.0;
                fvals[i] = v;
            }

            var scale = FitScaleLeastSquares(ys, fvals);

            var result = new List<Point>(pts.Length);
            for (var i = 0; i < pts.Length; i++)
            {
                var yHat = scale * fvals[i];
                result.Add(new Point(pts[i].XAxis, yHat));
            }

            return result;
        }

        public static List<Point> Approximate2D(
            IEnumerable<Point> data,
            Func<double, double, double> func)
        {
            if (data is null) throw new ArgumentNullException(nameof(data));

            var pts = data.ToArray();
            if (pts.Length == 0) throw new ArgumentException("Пустые данные.", nameof(data));

            var xs = new double[pts.Length];
            var ys = new double[pts.Length];
            var zs = new double[pts.Length];
            for (var i = 0; i < pts.Length; i++)
            {
                xs[i] = pts[i].XAxis;
                ys[i] = pts[i].YAxis;
                zs[i] = pts[i].ZAxis;
            }

            var fvals = new double[pts.Length];
            for (var i = 0; i < pts.Length; i++)
            {
                var v = func(xs[i], ys[i]);
                if (double.IsNaN(v) || double.IsInfinity(v)) v = 0.0;
                fvals[i] = v;
            }

            var scale = FitScaleLeastSquares(zs, fvals);

            var result = new List<Point>(pts.Length);
            for (var i = 0; i < pts.Length; i++)
            {
                var zHat = scale * fvals[i];
                result.Add(new Point(xs[i], ys[i], zHat));
            }

            return result;
        }
        
        private static double FitScaleLeastSquares(IReadOnlyList<double> t, IReadOnlyList<double> f)
        {
            double num = 0, den = 0;
            for (var i = 0; i < t.Count; i++)
            {
                num += t[i] * f[i];
                den += f[i] * f[i];
            }

            return den == 0 ? 0 : num / den;
        }
    }
}
