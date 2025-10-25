using System;
using BenchmarkDotNet.Running;

namespace Banchmark
{
    class Program
    {
        static void Main(string[] args)
        {
            BenchmarkRunner.Run<MyParserBenchmark>();
        }
    }
}
