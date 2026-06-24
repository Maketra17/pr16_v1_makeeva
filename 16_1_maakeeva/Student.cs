using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _16_1_maakeeva
{
    internal class Student
    {
        public string Name { get; set; }
        public string Group { get; set; }

        public Student(string surname, string group)
        {
            Name = surname;
            Group = group;
        }
    }
}
