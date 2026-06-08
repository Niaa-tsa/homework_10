using System;
using System.Collections.Generic;
using System.Text;

namespace homework_10
{
     class Violin : MusicalInstrument
    {
        public Violin(string name) : base(name) { }

        public override void Sound()
        {
            Console.WriteLine("Violin sound");
        }

        public override void Desc()
        {
            Console.WriteLine("A string instrument played with a bow.");
        }

        public override void History()
        {
            Console.WriteLine("Violin originated in the 16th century in Italy.");
        }
    }
}
