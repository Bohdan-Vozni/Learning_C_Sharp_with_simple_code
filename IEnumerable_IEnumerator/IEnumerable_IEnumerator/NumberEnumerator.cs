using System;
using System.Collections.Generic;
using System.Collections;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IEnumerable_IEnumerator
{
    internal class NumberEnumerator : IEnumerator<int>
    {
        private readonly int _start;
        private readonly int _count;
        private int _currentindex;

        public NumberEnumerator (int start, int count)
        {
            _start = start;
            _count = count;
            _currentindex = -1;
        }
        
        public int Current { 
            get 
            { 
                return _start + _currentindex;
            } 
        }

        object IEnumerator.Current => Current;

        public bool MoveNext()
        {
            if (_currentindex + 1 < _count)
            {
                _currentindex++;
                return true;
            }
            return false;
        }

        public void Reset()
        {
            _currentindex = -1;
        }

        public void Dispose ()
        {

        }

    }
}
