public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        for (int i = 0, r = 1; i < nums.Length - 1; r++) {
            if (nums[i] + nums[r] == target) return new[] { i, r };
            if (r == nums.Length - 1) {
                i++;
                r = i;
            }
        }

        return null;
    }
}
