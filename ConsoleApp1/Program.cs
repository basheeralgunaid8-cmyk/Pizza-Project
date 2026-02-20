using System;
using System.Linq;
namespace ConsoleApp1
{
    internal class Program
    {
        
      static void CheckWordsLength()
        {

            int n = int.Parse(Console.ReadLine());

            string [] words =new string[n];

            for(int i=0;i<n;i++)
            {
                words[i]= Console.ReadLine();
            }
            for (int i = 0; i < n; i++)
            {
                string word = words[i];

                if (word.Length > 10)
                {
                    Console.WriteLine(word[0] + (word.Length - 2).ToString() + word[word.Length-1]);
                }
                else
                {
                    Console.WriteLine(word);
                }
            }
        }
        static void Main(string[] args)
        {
            CheckWordsLength();
        }
    }
}
