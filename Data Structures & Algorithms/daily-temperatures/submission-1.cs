public class Solution {
    public int[] DailyTemperatures(int[] temperatures) {
        var result = new int[temperatures.Length];
        var waiting = new Stack<int>();

        if (temperatures.Length == 1) return new int[] {0};

        waiting.Push(0);

        for (int i = 1; i < temperatures.Length; i++) {
            while (waiting.Count > 0 && temperatures[i] > temperatures[waiting.Peek()]) {
                result[waiting.Peek()] = i - waiting.Pop();
            } 

            waiting.Push(i);
        }

        return result;
    }
}
