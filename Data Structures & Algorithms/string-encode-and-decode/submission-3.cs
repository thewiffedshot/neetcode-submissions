public class Solution {
    public string Encode(IList<string> strs) {
        if (strs.Count == 0) return null;

        var sb = new StringBuilder();

        for (int i = 0; i < strs.Count; i++) {
            sb.Append(strs[i]);
            sb.Append((char)0, 3);
        }

        return sb.ToString();
    }

    public List<string> Decode(string s) {
        if (s == null) return new List<string>();

        var strs = s.Split("\0\0\0");

        var result = new List<string>(strs);

        if (result.Count > 1) result.RemoveAt(result.Count - 1);

        return result;
    }
}
