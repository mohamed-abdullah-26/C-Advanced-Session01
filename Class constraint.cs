using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_Session01
{
    internal class Class_constraint<T> where T : class
    {
        public T Value { get; set; }
        public Class_constraint(T value)
        {
            Value = value;
        }
    }
}
