namespace homework_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MusicalInstrument v = new Violin("Violin");
            v.Show();
            v.Sound();
            v.Desc();
            v.History();

            Console.WriteLine();

            MusicalInstrument u = new Ukulele("Ukulele");
            u.Show();
            u.Sound();
            u.Desc();
            u.History();

            Console.WriteLine();

            MusicalInstrument c = new Cello("Cello");
            c.Show();
            c.Sound();
            c.Desc();
            c.History();

            Console.WriteLine();

            MusicalInstrument t = new Trombone("Trombone");
            t.Show();
            t.Sound();
            t.Desc();
            t.History();


        }
    }
}
