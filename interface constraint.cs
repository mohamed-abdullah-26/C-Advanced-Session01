using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_Session01
{
    internal class interface_constraint<T> where T : IPrintable
    {
        public void PrintItem(T item) => item.Print();
    }
}
