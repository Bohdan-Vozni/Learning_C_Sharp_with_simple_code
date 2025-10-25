namespace Yield_return
{
    class Student
    { 
        public string name { get; set; }
    
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            #region // для класа  NumberSequenceWithYield
            IEnumerable<int> sequence = new NumberSequenceWithYield(start: 10, count: 10);

            foreach (int i in sequence)
            {
                Console.WriteLine(i);
            }

            Console.WriteLine("\n\n");

            var enumerator = sequence.GetEnumerator();

            while (enumerator.MoveNext())
            {
                Console.WriteLine(enumerator.Current);
            }
            #endregion

            #region 
             foreach (var item in GetStudent())
            {
                Console.WriteLine(item.name);
            }

            #endregion
        }

        static IEnumerable<Student> GetStudent()
        {
            yield return new Student { name = "Max" };
            yield return new Student { name = "James" };
             yield return new Student { name = "Olivia" };
        }
    }
}
