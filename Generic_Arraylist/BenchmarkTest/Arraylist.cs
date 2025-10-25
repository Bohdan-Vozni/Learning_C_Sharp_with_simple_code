using BenchmarkDotNet.Attributes;
using Microsoft.Diagnostics.Tracing.Parsers.Clr;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BenchmarkTest
{
    [MemoryDiagnoser]
    public class Arraylist
    {
        [Benchmark]
        public void TestArraylistBenchmark () 
        {
            ArrayList arraylist = new ArrayList();
            
            for (int i = 0; i < 10000; i++)
            {
                arraylist.Add(i);
            }
        }

        [Benchmark]
        public void TestGenericListBenchmark () 
        {
            List<int> list = new List<int>();

            for (int i = 0; i < 10000; i++)
            {
                list.Add(i);
            }
        }

        [Benchmark]
        public void TestGenericListObjectBenchmark ()
        {
            List<object> list = new List<object>();
            for (int i = 0; i < 10000; i++)
            {
                list.Add(i);
            }
        }

    }
}
