using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ruti_Weisbeker
{
    //Question 2:
    internal class SmartArray
    {
        private struct Entry
        {
            public int Value;
            public int Version;
        }

        private readonly Entry[] _data;
        private int _globalValue;
        private int _globalVersion;
        private int _timer;

        public SmartArray(int size)
        {
            _data = new Entry[size];
            _globalVersion = -1; 
            _timer = 0;
        }

        // פעולה 1: O(1)
        public void Set(int key, int val)
        {
            _data[key] = new Entry
            {
                Value = val,
                Version = _timer++
            };
        }

        // פעולה 2: O(1)
        public int Get(int key)
        {
            if (_data[key].Version < _globalVersion)
            {
                return _globalValue;
            }
            return _data[key].Value;
        }

        // פעולה 3: O(1)
        public void SetAll(int val)
        {
            _globalValue = val;
            _globalVersion = _timer++;
        }
    }
}
