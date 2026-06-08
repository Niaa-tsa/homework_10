using System;
using System.Collections.Generic;
using System.Text;

namespace hw_10
{
     class Manager : Worker
    {
        public override void Print()
        {
            Console.WriteLine("Manager manages tasks");
        }
    }
}
