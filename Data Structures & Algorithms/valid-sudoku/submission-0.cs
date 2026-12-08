public class Solution {
    public bool IsValidSudoku(char[][] board) {
        var checkCollection = new Dictionary<char, int>();

        for (var i = 0; i < 9; i++) {
            for (var j = 0; j < 9; j++) {
                var c = board[j][i];
                if (c == '.') continue;
                if (checkCollection.ContainsKey(c)) return false;
                checkCollection.Add(c, 0);
            }

            checkCollection.Clear();
        }

        for (var j = 0; j < 9; j++) {
            for (var i = 0; i < 9; i++) {
                var c = board[j][i];
                if (c == '.') continue;
                if (c != '.' && checkCollection.ContainsKey(c)) return false;
                checkCollection.Add(c, 0);
            }

            checkCollection.Clear();
        }

        for (var y = 0; y < 3; y++) {
            for (var x = 0; x < 3; x++) {
                for (var i = 0; i < 3; i++) {
                    for (var j = 0; j < 3; j++) {
                        var c = board[j + x * 3][i + y * 3];
                        if (c == '.') continue;
                        if (checkCollection.ContainsKey(c)) return false;
                        checkCollection.Add(c, 0);
                    }
                }

                checkCollection.Clear();
            }
        }

        return true;
    }
}
