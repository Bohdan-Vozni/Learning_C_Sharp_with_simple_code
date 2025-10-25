using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

namespace Benchmark_yield
{
    [MemoryDiagnoser]
    [RankColumn]
    public class TestBenchmark
    {
        private const int N = 1;

        [Benchmark]
        public void TestYield ()
        {
            int sum = 0;
            foreach (int item in GenerateWithYield())
            {
                sum += item;
            }
        }

        private IEnumerable<int> GenerateWithYield()
        { 
            for (int i = 0; i < N; i++)
            {
                yield return i;
            }
        }

        [Benchmark]
        public void TestList()
        {
            int sum = 0;
            foreach (var item in GenerateWithList())
            {
                sum += item;
            }
        }

        private List<int> GenerateWithList()
        {
            var list = new List<int>();
            for (int i = 0; i < N; i++)
            {
                list.Add(i);
            }

            return list;
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            BenchmarkRunner.Run<TestBenchmark>();
        }
    }
}
