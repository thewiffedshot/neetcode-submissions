public class Solution {
    public int LongestConsecutive(int[] nums) {
        if (nums.Length == 0) return 0;

        var set = new HashSet<int>(nums);
        var walked = new HashSet<int>();

        var maxConsecutive = 1;

        foreach (var num in set) {
            if (walked.Contains(num)) continue;
            
            var nextNum = num + 1;
            var consecutive = 1;

            walked.Add(num);

            while (set.Contains(nextNum)) {
                walked.Add(nextNum);
                consecutive++;
                nextNum++;
            }

            maxConsecutive = consecutive > maxConsecutive ? consecutive : maxConsecutive;
        }
        
        return maxConsecutive;
    }
}
