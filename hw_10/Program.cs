namespace hw_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Worker[] workers = {
            new President(),
            new Security(),
            new Manager(),
            new Engineer()
        };

            foreach (var w in workers)
            {
                w.Print();
            }
        }
    }
}
