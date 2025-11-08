using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ClassDesigner
{
    public class Teacher : People
    {
        public Teacher(string name, int age) : base(name, age) { }

        public void Teach()
        {
            throw new System.NotImplementedException();
        }
    }
}