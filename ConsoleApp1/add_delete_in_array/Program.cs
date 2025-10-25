using System;
using System.Collections.Generic;
using System.ComponentModel.Design.Serialization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace add_delete_in_array
{
   
    class Delete
    {
        /// <summary>
        /// удаляє елемент масиву по індексу
        /// </summary>
        /// <param name="refarr"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        public int[] Deleteinfo( int[] refarr,int index)
        {
            int[] arr = new int [refarr.Length-1];
            
            for (int i = 0,j = 0; i < refarr.Length; i++,j++ )
            {
                if (i == index) { j--;  continue; }
                arr[j] = refarr[i];
                
            }
            
            return arr;
        }
    }
    class Add
    {
        /// <summary>
        /// длодає елемент масиву по індексу
        /// </summary>
        /// <param name="refarr"></param>
        /// <param name="arr"></param>
        /// <param name="index"></param>
        /// <param name="value"></param>
        public void Addinfo(ref int[] refarr, int[] arr, int index, int value)
        {
            int newsize = refarr.Length + 1;
            refarr = new int[newsize];
            for (int i = 0, j = 0; i < newsize; i++, j++)
            {
                if (index == i)
                {
                    refarr[i] = value;
                    j--;
                }
                else
                {
                    refarr[i] = arr[j];
                }
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Add add = new Add();
            Delete del = new Delete();

            int[] arr = { 1, 3, 2, 3 };

            add.Addinfo(ref arr, arr, 1, 123);

            foreach (int i in arr)
            {
                Console.Write(i + "\t ");
            }


            arr = del.Deleteinfo( arr,1);

            //Console.WriteLine("\nresult: " + arr[0]);

            Console.WriteLine();
            foreach (var i in arr)
            {
                Console.Write( i + "\t");
            }
        }
    }
    
}
