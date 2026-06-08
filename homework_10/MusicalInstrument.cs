using System;
using System.Collections.Generic;
using System.Text;

namespace homework_10
{
     class MusicalInstrument
    {
        public string Name { get; set; }

        public MusicalInstrument(string name)
        {
            Name = name;
        }

        public virtual void Sound()
        {
            Console.WriteLine("Instrument sound");
        }

        public virtual void Show()
        {
            Console.WriteLine("Instrument: " + Name);
        }

        public virtual void Desc()
        {
            Console.WriteLine("This is a musical instrument");
        }

        public virtual void History()
        {
            Console.WriteLine("History of the instrument");
        }
    }
}

