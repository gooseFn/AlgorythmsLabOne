using AlgorythmsLab.Benchmark;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorythmsLab.Algorithms
{
    public class MinPartitionDifferenceTask(int[] data): ITask
    {
        public void Run()
        {
            int result = 0;
            int total = data.Sum();
            bool[] dp = new bool[total / 2 + 1];
            dp[0] = true;

            foreach (int num in data)
                for (int j = total / 2; j >= num; j--)
                    dp[j] = dp[j] || dp[j - num];

            for (int j = total / 2; j >= 0; j--)
                if (dp[j]) 
                    result = total - 2 * j;
        }
    }
}
