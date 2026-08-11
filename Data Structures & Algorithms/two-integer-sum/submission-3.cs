public class Solution
{
    public int[] TwoSum(int[] nums, int target)
    {
        Dictionary<int, int> map = new Dictionary<int, int>();

        for (int i = 0; i < nums.Length; i++)
        {
            int current = nums[i];
            int complement = target - current;

            if (map.ContainsKey(complement))
            {
                return new int[] { map[complement], i };
            }

            map[current] = i;
        }

        return Array.Empty<int>();
    }
}