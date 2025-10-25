using System;
using System.Collections.Generic;
using System.Security;

namespace Generic_Arraylist
{
    public static class GenericSwapValue
    {
        public static void GenericSwap<T>(T a, T b)
        {
            T current = a;
            b = a;
            a = current;
        }

        public static void Swap(ref object a ,ref object b) 
        {
            object current = a;
            a = b;
            b = current;
        }

        public static T TryConect <T>()
        { 
            return default(T);
            
        }

    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
