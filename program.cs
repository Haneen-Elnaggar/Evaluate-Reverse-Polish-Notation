public class Solution {
    public int EvalRPN(string[] tokens) {
        Stack <int> myStack = new Stack<int>();
        foreach(string token in tokens){
            if(int.TryParse(token, out int num)){
                myStack.Push(num);
            }
            else{
                int operand2 = myStack.Pop();
                int operand1 = myStack.Pop();
                int result =0;
                switch(token){
                    case "+":
                        result = operand1 + operand2;
                        break;
                    case "-":
                        result = operand1 - operand2;
                        break;
                    case "*":
                        result = operand1 * operand2;
                        break;
                    case "/":
                        result = operand1 / operand2; 
                        break;            
                }
                myStack.Push(result);
            }
        }
        return myStack.Pop();
    }
}
