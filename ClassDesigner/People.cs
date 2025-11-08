using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ClassDesigner
{
    public abstract class People : Creature
    {
        public People(string name, int age) : base(name, age)
        {

        }

        public int Address
        {
            get => default;
            set
            {
            }
        }
    }
}