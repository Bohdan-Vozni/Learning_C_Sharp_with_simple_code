using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Generic_Arraylist;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

namespace BenchmarkTest
{
    [MemoryDiagnoser]
    [RankColumn]
    public class TestSwap
    {
        [Benchmark]
        public void TestGeneticSwapBenchmark()
        {
            int a = 10;
            int b = 20;
            GenericSwapValue.GenericSwap<int>(a,b);
            
        }

        [Benchmark]
        public void TestSwapBenchmark()
        {
            object a = 10;
            object b = 20;

            GenericSwapValue.Swap(ref a, ref b);
        }
    }
}
