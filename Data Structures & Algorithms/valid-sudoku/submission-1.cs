public class Solution {
    public bool IsValidSudoku(char[][] board) {
        for (var i = 0; i < 9; i++) {
            var dict = new Dictionary<char,int>();
            for (var j = 0; j < 9; j++) {
                var c = board[j][i];
                if (c == '.') continue;
                if (dict.ContainsKey(c)) return false;
                dict.Add(c, 0);
            }
        }

        for (var j = 0; j < 9; j++) {
            var dict = new Dictionary<char,int>();
            for (var i = 0; i < 9; i++) {
                var c = board[j][i];
                if (c == '.') continue;
                if (c != '.' && dict.ContainsKey(c)) return false;
                dict.Add(c, 0);
            }
        }

        for (var y = 0; y < 3; y++) {
            for (var x = 0; x < 3; x++) {
                var dict = new Dictionary<char,int>();
                for (var i = 0; i < 3; i++) {
                    for (var j = 0; j < 3; j++) {
                        var c = board[j + x * 3][i + y * 3];
                        if (c == '.') continue;
                        if (dict.ContainsKey(c)) return false;
                        dict.Add(c, 0);
                    }
                }
            }
        }

        return true;
    }
}
