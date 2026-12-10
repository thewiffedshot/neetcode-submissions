public class Solution {
    public bool IsValid(string s) {
        var parentheses = new Stack<char>();

        foreach (var c in s) {
            switch (c) {
                case '(':
                    parentheses.Push(c);
                    break;
                case ')':
                    if (parentheses.Count == 0) return false;

                    if (parentheses.Peek() == '(') {
                        parentheses.Pop();
                    } else {
                        parentheses.Push(c);
                    }
                    break;
                case '{':
                    parentheses.Push(c);
                    break;
                case '}':
                    if (parentheses.Count == 0) return false;

                    if (parentheses.Peek() == '{') {
                        parentheses.Pop();
                    } else {
                        parentheses.Push(c);
                    }
                    break;
                case '[':
                    parentheses.Push(c);
                    break;
                case ']':
                    if (parentheses.Count == 0) return false;

                    if (parentheses.Peek() == '[') {
                        parentheses.Pop();
                    } else {
                        parentheses.Push(c);
                    }
                    break;
                default:
                    return false;
            }
        }

        return parentheses.Count == 0;
    }
}
