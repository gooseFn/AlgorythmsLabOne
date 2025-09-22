using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorythmsLab.Benchmark
{
    public interface ILogicalSteps : ITask
    {
        int Steps { get; }
        void ResetSteps();
    }
}
