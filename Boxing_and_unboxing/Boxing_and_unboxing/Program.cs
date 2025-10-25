using System;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

namespace Boxing_and_unboxing
{
    [MemoryDiagnoser]
    [RankColumn]
    public class Boxig_Test
    {
        object b;

        [Benchmark]
        public void NoBoxing ()
        { 
            int a = 1;
            int b = a;
            a += b;

        }

        [Benchmark]
        public void Boxing()
        {
            int a = 1;
             b = a;
            a += (int)b;
        }
    }

    interface Boxing_struct 
    {
        void Print();
    }

    struct Point : Boxing_struct
    {
        public required int x { get; set; }
        public required int y { get; set; }
        

        public void Print()
        {
            Console.WriteLine($"X: {x} Y: {y}");
        }
    }

    class Program
    {
        static void Print (Boxing_struct bx)
        {
            bx.Print();
        }

        static void Main(string[] args)
        {
            // BenchmarkRunner.Run<Boxig_Test>();

            var result = new Point { x = 5, y = 5 };

            Print (result);  // упаковка даних
        }
    }
}
