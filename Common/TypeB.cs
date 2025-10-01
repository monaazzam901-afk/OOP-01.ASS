using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    internal class TypeB
    {
        public TypeB() { 
        Type_A type_A = new Type_A();
         //   type_A.x = 3; //invalid private
            type_A.y = 1;   //valid internal in the same project
            type_A.z = 2;   //valid public
        }  
    }
}
