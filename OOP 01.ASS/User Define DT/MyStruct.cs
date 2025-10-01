using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_01.ASS.User_Define_DT
{
    internal struct MyStruct
    {
        // 1.Attribure
        int MyAttribute; //Default ==> Private

        //2. Function
        internal void MyFunction()
        {
            Console.WriteLine("hello");

        }
        //3. property
        public int Myproperty { get; set; }

        //4. EVENT
    }
}
