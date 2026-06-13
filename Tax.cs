using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T3
{
    internal class Tax
    {
        public int amount =0;
        public void PayTax(int amount)
        {
            this.amount += amount;
        }

    }


    internal class Tax2
    {
        public int amount = 0;
        public void PayTax(int amount)
        {
            this.amount += amount;
        }

    }
}
