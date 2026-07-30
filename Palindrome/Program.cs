using System;
using System.IO;

namespace Palindrome
{
    public class Program
    {
        public static void Main()
        {
            const string fileName = "UKACD17.TXT";

            // We're just checking to see if the file exists
            if (!File.Exists(fileName))
            {
                Console.WriteLine("File not found.");
                return;
            }

            int count = 0;

            // ReadLines reads the file line by line instead of loading it all at once
            foreach (string word in File.ReadLines(fileName))
            {
                if (Palindrome.T(word))
                {
                    Console.WriteLine(word);
                    count++;
                }
            }

            Console.WriteLine("Found {0} palindromes.", count);
            Console.ReadLine();
        }
    }
}
