public class Solution {
    public bool IsAnagram(string s, string t) {
        var ds = new Dictionary<char, int>();
        var dt = new Dictionary<char, int>();

        foreach (var c in s) {
            if (!ds.ContainsKey(c)) {
                ds[c] = 1;
            }

            ds[c]++;
        }

        foreach (var c in t) {
            if (!dt.ContainsKey(c)) {
                dt[c] = 1;
            }

            dt[c]++;
        }

        return ds.Count == dt.Count && !ds.Except(dt).Any();
    }
}
