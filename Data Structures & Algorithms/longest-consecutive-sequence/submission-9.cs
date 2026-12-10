public class Solution {
    public int LongestConsecutive(int[] nums) {
        if (nums.Length == 0) return 0;

        var set = new HashSet<int>(nums);

        var maxConsecutive = 1;

        foreach (var num in set) {
            if (set.Contains(num - 1)) continue;

            var nextNum = num + 1;
            var consecutive = 1;

            while (set.Contains(nextNum)) {
                consecutive++;
                nextNum++;
            }

            maxConsecutive = consecutive > maxConsecutive ? consecutive : maxConsecutive;
        }
        
        return maxConsecutive;
    }
}
