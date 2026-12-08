public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        var numCounts = new Dictionary<int, int>(10000);

        foreach (var i in nums) {
            if (numCounts.ContainsKey(i))
                numCounts[i]++;
            else numCounts.Add(i, 1);
        }

        return numCounts.OrderByDescending(x => x.Value).Take(k).Select(x => x.Key).ToArray();
    }
}
