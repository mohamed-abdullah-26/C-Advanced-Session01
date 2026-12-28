using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_Session01
{
    internal class new_constraint<T> where T : new()
    {
        public T CreateInstance()
        {
            return new T();
        }
    }
}
