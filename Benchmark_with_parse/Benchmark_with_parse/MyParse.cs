using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banchmark_with_parse
{
    public class MyParse
    {
        public int TryCathParse(string str)
        {
            try
            {
                return int.Parse(str);
            }
            catch (Exception)
            {
                return new int();
            }
        }

        public int TryParse(string str)
        {
            if (!int.TryParse(str, out int result)) return result;
            return result; //yuiytfugfff
        }
    }
}
