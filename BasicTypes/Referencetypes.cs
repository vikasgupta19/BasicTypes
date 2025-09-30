using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicTypes
{
    internal class Referencetypes
    {
        internal void Method1(Grade b)
        {
            b = new Grade();
            b.Name = "Test1";
            b.Price = 1;
        }
        internal void Method2(ref Grade b)
        {
            // b = new Grade();
            b.Name = "Test2";
            b.Price = 2;
        }
        internal void Method3(out Grade b)
        {
            b = new Grade();
            b.Name = "Test3";
            b.Price = 3;
        }
        internal void Method4(in Grade b)
        {
            b.Name = "Test4";
            b.Price = 4;
        }
    }

    internal class Grade
    {
        public string Name { get; set; }
        
        public int Price { get; set; }
    }
}
