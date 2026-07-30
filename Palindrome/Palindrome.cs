namespace Palindrome
{
    public static class Palindrome
    {
        public static bool T(string s)
        {
            if(string.IsNullOrWhiteSpace(s))
            {
                return false;
            }
                
            int left = 0;
            int right = s.Length - 1;

            // Instead of using recursion, we compare
            // the characters at both ends of the word
            // and then move toward the center.
            while (left < right)
            {
                if(s[left] != s[right])
                    {
                        return false;
                    }
                left++;
                right--;
            }
            return true;
        }
    }
}