using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_Session01
{
    internal class Struct_constraint<T> where T : struct
    {
        public T Value { get; set; }
        public Struct_constraint(T value)
        {
            Value = value;
        }
    }
}
