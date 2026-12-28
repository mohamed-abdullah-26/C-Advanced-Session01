using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_Session01
{
    internal class ObjectConsumer: IConsumer<object>
    {
        public void Consume(object item) => Console.WriteLine(item);
    }
}
