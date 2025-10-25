
namespace IEnumerable_IEnumerator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IEnumerable<int> sequence = new NumberSequence(3, 6);
            
            foreach (int i in sequence)
            {
                Console.WriteLine(i);
            }

            var enumarator = sequence.GetEnumerator();

            while( enumarator.MoveNext())
            {
                Console.WriteLine(enumarator.Current);
            }
        }
    }
}
