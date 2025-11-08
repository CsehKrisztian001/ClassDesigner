using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ClassDesigner
{
    public abstract class Creature
    {
        public Creature(string name, int age)
        {
            throw new System.NotImplementedException();
        }

        public int Age
        {
            get => default;
            set
            {
            }
        }

        public string Name
        {
            get => default;
            set
            {
            }
        }

        public void Eat()
        {
            throw new System.NotImplementedException();
        }

        public void Move()
        {
            throw new System.NotImplementedException();
        }

        public void Play()
        {
            throw new System.NotImplementedException();
        }

        public void Sleep()
        {
            throw new System.NotImplementedException();
        }
    }
}