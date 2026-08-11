public class Solution
{
    public bool IsAnagram(string s, string t)
    {
        // Step 1: If lengths are different, they can't be anagrams
        if (s.Length != t.Length)
        {
            return false;
        }

        // Step 2: Create a frequency array for 26 lowercase letters
        int[] frequency = new int[26];

        // Step 3: Count characters in the first string
        foreach (char ch in s)
        {
            frequency[ch - 'a']++;
        }

        // Step 4: Subtract counts using the second string
        foreach (char ch in t)
        {
            frequency[ch - 'a']--;
        }

        // Step 5: Check if all counts are zero
        foreach (int count in frequency)
        {
            if (count != 0)
            {
                return false;
            }
        }

        return true;
    }
}