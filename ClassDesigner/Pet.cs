using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ClassDesigner
{
    public class Pet : Creature
    {
        public Pet(string name, int age, Species species) : base(name, age)
        {
            this.Species = species;
        }

        public Species Species
        {
            get => default;
            set
            {
            }
        }
    }
}