using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_01.ASS
{
    internal class Student
    {
        public int Id { get; set; } 
        public string Name { get; set; }    
        public GenderEnum gender { get; set; }  
        public GenderEnum Grade { get; set; }   
        public Branches Branch { get; set; }    
    }
}
