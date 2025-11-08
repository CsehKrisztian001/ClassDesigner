using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ClassDesigner
{
    public class Student : People
    {
        public Student(string name, int age) : base(name, age) { }

        public void Learn()
        {
            throw new System.NotImplementedException();
        }
    }
}