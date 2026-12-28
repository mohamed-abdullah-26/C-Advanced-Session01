using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_Session01
{
    internal class Container <T>
    {
        private T _item;

        public void Add(T item) => _item = item;

        public T Get() => _item;

    }
}
