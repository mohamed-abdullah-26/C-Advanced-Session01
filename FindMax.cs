using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_Session01
{
    internal class FindMax
    {
        public static T FindMaximum<T>(T[] arr) where T : IComparable<T>
        {
            T max = arr[0];
            foreach (T item in arr)
            {
                if (item.CompareTo(max) > 0)
                {
                    max = item;
                }
            }
            return max;
        }





    }
}

