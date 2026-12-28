using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_Session01
{
    internal class Shelter<T> where T : Animal
    {

        public void Register(T animal) => Console.WriteLine(animal.Name);
    }
}
