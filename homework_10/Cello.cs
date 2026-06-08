using System;
using System.Collections.Generic;
using System.Text;

namespace homework_10
{
    internal class Cello : MusicalInstrument
    {
        public Cello(string name) : base(name) { }

        public override void Sound()
        {
            Console.WriteLine("Cello sound");
        }

        public override void Desc()
        {
            Console.WriteLine("large string instrument with deep tones");
        }

        public override void History()
        {
            Console.WriteLine("Cello developed in the 16th century");
        }
    }
}
