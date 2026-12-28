using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_Session01
{
    internal class Pair<TKey, TValue>
    {
        private TKey _key;
        private TValue _value;
        public Pair(TKey key, TValue value)
        {
            _key = key;
            _value = value;
        }
        public TKey Key => _key;
        public TValue Value => _value;
    }
    
    
}
