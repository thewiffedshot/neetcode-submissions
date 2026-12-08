public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        var stringCounts = new Dictionary<string, List<string>>();

        foreach (var str in strs) {
            var key = GetStringKey(str);

            if (!stringCounts.ContainsKey(key)) {
                stringCounts[key] = new List<string>();
            }

            stringCounts[key].Add(str);
        }

        return stringCounts.Values.ToList();
    }

    public string GetStringKey(string str) {
        var stringCount = new int[26];

        foreach (var c in str) {
            stringCount[c - 'a']++;
        }

        return string.Join("-", stringCount);
    }
}
