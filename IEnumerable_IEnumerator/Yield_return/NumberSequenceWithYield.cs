using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Yield_return
{
    internal class NumberSequenceWithYield : IEnumerable<int>
    {
        public int _start;
        public int _count;
        public NumberSequenceWithYield(int start, int count) 
        { 
            _start = start;
            _count = count;
        }
        public IEnumerator<int> GetEnumerator()
        {
            for (int  i = 0; i < _count;i++)
            {
                yield return _start + i;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
