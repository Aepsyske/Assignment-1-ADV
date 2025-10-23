using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp16
{
    internal class Range<T> where T : IComparable<T>
    {
        public T min {  get; set; }
        public T max { get; set; }
        public Range(T min, T max)
        {
            if(min.CompareTo(max) > 0) { throw new Exception("Min Can't Be Bigger Than Max."); }
            this.min = min;
            this.max = max;
        }

        public bool IsInRange(T value)
        {
            return value.CompareTo(max) <= 0 && value.CompareTo(min) >= 0;
        }

        public double Length()
        {
            double Min = Convert.ToDouble(min);
            double Max = Convert.ToDouble(max);
            return Max - Min;
        }
    }
}
