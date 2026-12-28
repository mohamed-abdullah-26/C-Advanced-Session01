using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_Session01
{
    internal class StringProducer : IProducer<string>
    {
        public string Produce() => "Hello";
    }
}
