using System;
using System.Collections.Generic;
using System.Text;

namespace homework_10
{
     class Ukulele : MusicalInstrument
    {
        public Ukulele(string name) : base(name) { }

        public override void Sound()
        {
            Console.WriteLine("Ukulele sound");
        }

        public override void Desc()
        {
            Console.WriteLine("A small guitar-like instrument");
        }

        public override void History()
        {
            Console.WriteLine("Ukulele originated in Hawaii in the 19th century");
        }
    }
}
