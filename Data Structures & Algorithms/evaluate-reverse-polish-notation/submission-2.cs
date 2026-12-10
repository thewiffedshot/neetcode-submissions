public class Solution {
    private Stack<int> evals = new Stack<int>();

    public int EvalRPN(string[] tokens) {
        foreach (var t in tokens) {
            int operand1, operand2;

            switch (t) {
                case "+":
                    operand2 = evals.Pop();
                    operand1 = evals.Pop();
                    
                    evals.Push(operand1 + operand2);
                break;
                case "-":
                    operand2 = evals.Pop();
                    operand1 = evals.Pop();

                    evals.Push(operand1 - operand2);
                break;
                case "*":
                    operand2 = evals.Pop();
                    operand1 = evals.Pop();

                    evals.Push(operand1 * operand2);
                break;
                case "/":
                    operand2 = evals.Pop();
                    operand1 = evals.Pop();

                    evals.Push(operand1 / operand2);
                break;
                default:
                    evals.Push(int.Parse(t));
                    break;
            }
        }

        return evals.Pop();
    }
}
