using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_ADV01.Properties
{
    public class fixedlist<T>
    {
        private T[] items;
        private int count;
        private int capacity;

        public fixedlist(int capacity)
        {
            if (capacity <= 0) throw new ArgumentException("capacity must be > 0");
            this.capacity = capacity;
            this.items = new T[capacity];
            this.count = 0;
        }

        public void add(T item)
        {
            if (count >= capacity)
                throw new InvalidOperationException("list is full, cannot add more elements");
            items[count++] = item;
        }

        public T get(int index)
        {
            if (index < 0 || index >= count)
                throw new IndexOutOfRangeException("invalid index");
            return items[index];
        }
    }

}
