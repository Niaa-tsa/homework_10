using System;
using System.Collections.Generic;
using System.Text;

namespace homework_10
{
    internal class Trombone : MusicalInstrument
    {
        public Trombone(string name) : base(name) { }

        public override void Sound()
        {
            Console.WriteLine("Trombone sound");
        }

        public override void Desc()
        {
            Console.WriteLine("A brass instrument with a slide");
        }

        public override void History()
        {
            Console.WriteLine("Trombone appeared in the 15th century");
        }
    }
}
