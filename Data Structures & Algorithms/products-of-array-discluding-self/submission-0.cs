public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        var prefix = new int[nums.Length];
        var postfix = new int[nums.Length];

        for (int i = 0, j = nums.Length - 1; i < nums.Length; i++, j--) {
            if (i == 0) {
                prefix[i] = nums[i];
                postfix[j] = nums[j];
                continue;
            }

            prefix[i] = prefix[i - 1] * nums[i];
            postfix[j] = postfix[j + 1] * nums[j];
        }

        var result = new int[nums.Length];

        for (int i = 0; i < nums.Length; i++) {
            if (i == 0) {
                result[i] = postfix[i + 1];
                continue;
            }

            if (i == nums.Length - 1) { 
                result[i] = prefix[i - 1];
                continue;
            }

            var prefixIndex = i - 1;
            var postfixIndex = i + 1;

            result[i] = prefix[prefixIndex] * postfix[postfixIndex];
        }

        return result;
    }
}
