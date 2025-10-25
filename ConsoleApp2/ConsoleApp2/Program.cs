using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml.XPath;

namespace ConsoleApp2
{
    public class actionArray
    {
        public void initArray<T> (T type, int size) 
        {
            T[] arr = new T[size];

        }

        public void outputArr( in int[] arr,int index = 0)
        {
          
            if ((arr?.Length ?? 0) == 0) 
            {
                Console.WriteLine("Null in array");
                return;
            }

            if ( index >= arr.Length) return;
            
            Console.WriteLine(arr[index]);
            

            outputArr(arr,++index);
        }

        public void sum (in int[] arr, out int result,int i = -1)
        {
            if ((arr?.Length ?? 0) == 0 || i >= arr.Length - 1 )
            {
                result = 0;
                return;
            }
            sum(arr,out result,++i);
            result += arr[i];
        }

        public int sumNumeric(int number, int result = 0)
        {
            if(number == 0)  return result;
            
            result += number % 10;

            return sumNumeric(number / 10, result);


        }

        public void sumNumeric1 (int number, out int result)
        {
            if (number == 0)
            {
                result = 0;
                return;
            }

            sumNumeric1(number / 10, out result);
             
            result += number % 10;
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = new int[10];

            int[] arr1 =  { 1, 3, 4, 5 }; // = null;

            actionArray actionArray = new actionArray();
            Random rand = new Random();

            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = rand.Next(1, 10);
            }

            actionArray.outputArr(arr: in arr1);


            int result;

            actionArray.sum(arr: in arr1, result: out result);
            Console.WriteLine("Sum: " + result);


            Console.WriteLine( "Result sumNumeric: " + actionArray.sumNumeric(1125));

            actionArray.sumNumeric1(1125, out int a);
            Console.WriteLine( "Result sumNumeric1: " + a );

            Console.ReadKey();

        }
    }
}
