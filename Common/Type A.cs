using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public class Type_A
    {
        private int X;
        internal int y;
        public int z;
        public Type_A()
        {
            X = 1;  // private is accsesable within its scope
            y= 2;   // internal  is accsesable within its scope
            z= 3;   //public is accsesable within its scope
        }
    }
}
