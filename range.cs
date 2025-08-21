using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_ADV01.Properties
{
    public class range<T> where T : IComparable<T>
    {
        private T min;
        private T max;

        public range(T min, T max)
        {
            if (min.CompareTo(max) > 0)
                throw new ArgumentException("min cannot be greater than max");
            this.min = min;
            this.max = max;
        }

        public bool isinrange(T value)
        {
            return value.CompareTo(min) >= 0 && value.CompareTo(max) <= 0;
        }

        public dynamic length()
        {
            return (dynamic)max - (dynamic)min;
        }
    }
}
