using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ref1
{
    internal class Program
    {
        static void Ref (string a )
        {
            a = "Wa";
        }

        static void Main(string[] args)
        {
            string a = "w";

            Ref (a);

            Console.WriteLine(a);

        }
    }
}
