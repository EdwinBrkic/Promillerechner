using System;

namespace PromillenRechner
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Promillerechner ===");

            PromilleRechner rechner = new PromilleRechner();
            rechner.BerechnePromille();

            Console.WriteLine("\nDrücke eine Taste zum Beenden...");
            Console.ReadKey();
        }
    }
}
