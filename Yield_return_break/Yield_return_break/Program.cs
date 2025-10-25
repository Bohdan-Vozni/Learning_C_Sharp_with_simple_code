using System.Diagnostics;

namespace Yield_return_break
{
    internal class Program
    {
        static IEnumerable<int> GetValue( IEnumerable<int> arr)
        {
            if (arr == null) yield break;

            foreach (var  item in arr)
            {
                if (item % 2 == 0) yield return item;
            }
        }

        static IEnumerable<int> GetValue()
        {
            yield return 0;
            yield return 1;
            yield return 2;
            yield break;
            yield return 3;
        }

        public static IEnumerable<int> GetValueWithTimeout (TimeSpan timeout)
        {
            var stopwatch = Stopwatch.StartNew();

            for (int i = 0;; i++)
            {
                if ( stopwatch.Elapsed >= timeout )
                {
                    Console.WriteLine("Timeout reached. Stopping iteration... ");
                    yield break;
                }
                yield return i;
            }
        }

        static void Main(string[] args)
        {
            int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8 };

           var IE = GetValue (arr);

            foreach (var item in GetValueWithTimeout(TimeSpan.FromSeconds(0.01)))
            {
                Console.WriteLine(item);
            }
            
        }
    }
}
