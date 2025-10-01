using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_01.ASS.User_Define_DT
{
    internal interface IMyInterface
    {
        //1. signture of method :
        public void MyFunction();

        //2. signture of property :
        public int MyPrpperty { get; set; }

        //3. fully implemented method ==> c# 0.8
        public void MyFunction02()
        {
        
        Console.WriteLine("hello world!");
        }

    }
}
