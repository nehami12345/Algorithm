using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class ex2
    {
        public class CachedValue
        {
            public int Value { get; set; }
            public DateTime Time { get; set; }
        }
        public Hashtable hashtable = new();
        int temp = 0;
        DateTime allTime = DateTime.MinValue;

        public void Set(int key, int value)
        {
            this.hashtable[key] = new CachedValue
            {
                Value = value,
                Time = DateTime.Now
            };
        }

        public int Get(int key)
        {
            if (this.hashtable.ContainsKey(key))
            {
                var item = (CachedValue)this.hashtable[key];
                if (item.Time > this.allTime)
                    return item.Value;
            }

            if (!this.hashtable.ContainsKey(key))
                return int.MinValue;

            return temp;
        }

        public void SetAll(int val)
        {
            temp = val;
            allTime = DateTime.Now;
        }
    }
}
