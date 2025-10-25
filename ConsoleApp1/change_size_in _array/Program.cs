using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace change_size_in__array
{

    internal class Program
    {
        /// <summary>
        /// змінює кількість елементів в масиві
        /// </summary>
        /// <param name="array"></param>
        static void Resize(ref int[] array)
        {
            Console.Write("Input number change array: ");
            int size;
            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out size)) break;
                Console.WriteLine("Error");
            }
            array = new int[size];
        }

        static void Main(string[] args)
        {
            int[] arr = new int[10];

            Resize(ref arr);

            Console.WriteLine(arr?.Length ?? 0); // оператор умовного обєднання з null  і обєднання з null
        }
}
    } 
