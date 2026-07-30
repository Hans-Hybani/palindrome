// CODE REVIEW
using System;

namespace Palindrome
{
    // Unusual import within the namespace
    using System.IO;

    public class Program
    {
        public static void Main()
        {
            int c = 0;

            // Here, the entire file is loaded into memory at once,
            // which could have consequences on a machine with limited memory.
            // There is also no check to ensure the file actually exists before reading it; the program could crash in such a scenario.
            string[] l = File.ReadAllLines("UKACD17.TXT");
            for (int i = 0; i < l.Length; i++)
            {
                string ll = l[i];
                if (T(ll))
                {
                    Console.WriteLine(ll);
                    c++;
                }
            }

            Console.WriteLine("Found {0} palindromes.", c);

            // BIG PROBLEM: This function says that “noon” isn't a palindrome,
            // even though it clearly is one. The bug stems from the fact that it only
            // handles the case where there is exactly one character left at the end. But for an even-length word
            // (like “noon”), when removing letters from both ends, you eventually
            // end up with an empty string, not a single character—and that case is
            // not handled, so the result is incorrect.
            // Result: the program misses all true palindromes of even length.
            Console.WriteLine(T("noon"));
            Console.ReadLine();
        }

        private static bool T(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return false;
            return s.Length == 1 || (s[0] == s[s.Length - 1] && T(s.Substring(1, s.Length - 2)));
        }
    }
}
