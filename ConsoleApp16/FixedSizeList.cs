using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp16
{
    internal class FixedSizeList<T>
    {
        private List<T> items;
        private int Capacity;
        public FixedSizeList(int Capacity)
        {
            if(Capacity <= 0) { throw new ArgumentException("Capacity Must Not Be Empty."); }
            this.Capacity = Capacity;
            items = new List<T>();
        }
        public void Add(T item)
        {
            if(items.Count >= Capacity) { throw new ArgumentException("List Is Full."); }
            items.Add(item);
        }

        public T Get(int index)
        {
            if(index <= 0 || index > items.Count) { throw new ArgumentException($"Invalid Index. Choose Index Between 1 - {items.Count}"); }
            return items[index - 1];
        }
    }
}
