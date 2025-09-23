using AlgorythmsLab.Benchmark;

public class ClassicQuickPowTask : ILogicalSteps
{
    private readonly int[] _data;
    private readonly double _x;
    public int Steps { get; private set; }

    public ClassicQuickPowTask(int[] data, double x = 2.0)
    {
        _data = data;
        _x = x;
        Steps = 0;
    }

    public void Run()
    {
        var result = _x;
        foreach (var exponent in _data)
        {
            result = Pow(result, exponent);
        }
    }

    private double Pow(double @base, int exponent)
    {
        var c = @base;
        var result = 1d;
        var k = exponent;

        while (k != 0)
        {
            Steps++; // Считаем каждый шаг цикла

            if (k % 2 == 0)
            {
                c *= c;
                k /= 2;
            }
            else
            {
                result *= c;
                k--;
            }
        }

        return result;
    }
}