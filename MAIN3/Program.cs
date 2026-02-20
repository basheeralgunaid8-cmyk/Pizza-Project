using System;


namespace MAIN3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter number: ");
            int x = int.Parse(Console.ReadLine());
            Console.Write("Enter your name: ");
            string s = Console.ReadLine();
            Console.WriteLine("value : "+ s);
            Console.WriteLine("Value: " + x);
        }
    }
}
