using System;

namespace inl34
{
    class Program
    {
        static void Main(string[] args)
        {
            int minuter = 0;
            int sekunder = 0;
            int tTid = 0;
            int maxTid = 4 * 60 + 20;
            int minTid = 2 * 60 + 45;

            Console.WriteLine("Hur många minuter är din låt?");
            minuter = Int32.Parse(Console.ReadLine());
            Console.WriteLine("Hur många sekunder är din låt?");
            sekunder = Int32.Parse(Console.ReadLine());
            tTid = minuter * 60 + sekunder;

            if(tTid > maxTid)
            {
                Console.WriteLine("Låten är för lång!");
            }
            else if(tTid < minTid)
            {
               Console.WriteLine("Låten är för kort!");
            }
            else
            {
                Console.WriteLine("Denna låten får vara med!");
            }
            

        }
    }
}