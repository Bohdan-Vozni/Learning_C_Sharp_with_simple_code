using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace @enum
{
    internal class Program
    {
        enum DayOfWeek : byte
        {
            Monday = 1,
            Tuesday,
            Wednesday,
            Thursday,
            Friday,
            Saturday,
            Sunday,

        
        }

        enum Color
        {
            Red,
            Green,
            Blue,
            Yellow,
            White,
        }

        static string typedef()
        {
            string str = string.Empty;


            return str;
        }

        static DayOfWeek GetNextDay (DayOfWeek day)
        {
            if (day < DayOfWeek.Sunday) return day + 1;
            return DayOfWeek.Monday;
        }

        static void Main(string[] args)
        {
            DayOfWeek day = DayOfWeek.Monday;

            Console.WriteLine(Enum.GetUnderlyingType(typeof(DayOfWeek)));
            
            Console.WriteLine(day);

            Console.WriteLine((int)day);

            Console.WriteLine((DayOfWeek)3);

            DayOfWeek nextDay = GetNextDay(day);
            Console.WriteLine(nextDay);
            Console.WriteLine("======================================================================================");

            DayOfWeek dayofweek;

            byte value = 5;

            if (Enum.IsDefined(typeof(DayOfWeek), value)) 
            {
                dayofweek = (DayOfWeek)value;
            }
            else 
            {
                throw new Exception("not value");
            }
            Console.WriteLine(dayofweek);

            Console.WriteLine("======================================================================================");

            var values = Enum.GetValues(typeof(Color));

            foreach (var item  in values)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("======================================================================================");

            Console.Write("input color: ");
            string str  = Console.ReadLine();

            Color color = (Color)Enum.Parse(typeof(Color), str, ignoreCase: true);

            Console.WriteLine(color);

            switch (color)
            {
                case Color.Red:
                {
                    Console.WriteLine("Result red");
                    break;
                }
                    

                case Color.Green:
                    break;

                case Color.Blue:
                    break;

                case Color.Yellow:
                    break;

                case Color.White:
                    break;


                default:
                    break;
            }

            Console.ReadKey();
        }
    }

}
