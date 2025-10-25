using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Обєднання_з_Null
{
    public class action
    {
        public void Action( string str, params object[] arr) 
        {
            int result = 1;

            if (str == "*")
            {
                foreach (int i in arr)
                {
                    result *= i;
                }
            }
            Console.WriteLine("Result: " + result);
 
        }
    }
    // tff
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 9,8,9};
        
            int a = arr?.Length ?? 0;

            Console.WriteLine(arr?.Length ?? 0);

            var action = new action();

            //action = null;

            action?.Action("*", 2, 3, 4,"d");

            Console.WriteLine("continue");
            Console.WriteLine("continue");
            Console.WriteLine("continue");
            Console.WriteLine("continue");

        }
    }
}
