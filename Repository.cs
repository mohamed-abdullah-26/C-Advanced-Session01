using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;

namespace C__Advanced_Session01
{
    internal class Repository<T> where T : class, new()
    {
        public T CreateNew() => new T();
    }
}
