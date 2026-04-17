using System.Data;
using System.Runtime.CompilerServices;

class Program
{
    static void Main()
    {
        Console.WriteLine("Please enter your calculation");
        string Calculation = Console.ReadLine();
        List<string> ParsedCalc = new List<string>();
        Stack<string> EvalStack = new Stack<string>();
        Queue<string> EvalQueue = new Queue<string>();
        Stack<double> Answer = new Stack<double>();

        ParseCalc(Calculation,ParsedCalc);

        foreach (string Token in ParsedCalc)
        {
            Evaluate(EvalStack,EvalQueue,Token);
        }
        

        if (EvalStack.Count != 0)
        {
            while (EvalStack.Count > 0)
            {
                EvalQueue.Enqueue(EvalStack.Pop());
            }
        }
        
        ProduceAnswer(Answer,EvalQueue);

        Console.WriteLine(Answer.Pop());
    }

    static void ParseCalc(string Calculation,List<string> ParsedCalc)
    {
            int Lastop = 0;
            for (int i = 0; i < Calculation.Length; i++)
            {
                if (Calculation[i] == '(' || Calculation[i] == ')' || Calculation[i] == '^' || Calculation[i] == '*'
                || Calculation[i] == '/' || Calculation[i] == '+' || Calculation[i] == '-')
                {
                    if (Lastop == 0)
                    {
                        ParsedCalc.Add(Calculation.Substring(0,i));
                        ParsedCalc.Add(Calculation[i].ToString());
                    }
                    else
                    {
                        ParsedCalc.Add(Calculation.Substring(Lastop + 1,i - (Lastop + 1)));
                        ParsedCalc.Add(Calculation[i].ToString());
                    }
                    
                    Lastop = i;
                }
            }

            ParsedCalc.Add(Calculation.Substring(Lastop + 1,(Calculation.Length) - (Lastop + 1)));
        
    }

    static void Evaluate(Stack<string> EvalStack,Queue<string> EvalQueue, string value)
    {
        

        if (value[0] >= 33 && value[0] <= 47 || value[0] == '^')
        {

            if (EvalStack.Count != 0)
            {
                
                while (EvalStack.Count != 0 && GetPresidence(value[0]) < GetPresidence(EvalStack.Peek()[0]))
                {  
                    EvalQueue.Enqueue(EvalStack.Pop());
                }
                EvalStack.Push(value);
            }
            else {EvalStack.Push(value);}
        }
        else
        {
            EvalQueue.Enqueue(value);
        }
 
    }

    static void ProduceAnswer(Stack<double> AnswerStack,Queue<string> EvalQueue)
    {
        while (EvalQueue.Count > 0)
        {
            if (!(EvalQueue.Peek()[0] >= 33 && EvalQueue.Peek()[0] <= 47 || EvalQueue.Peek()[0] == '^'))
            {
                AnswerStack.Push(double.Parse(EvalQueue.Dequeue()));
            }
            else if (EvalQueue.Peek()[0] >= 33 && EvalQueue.Peek()[0] <= 47 || EvalQueue.Peek()[0] == '^')
            {
                double Operand2 = AnswerStack.Pop();
                double Operand1 = AnswerStack.Pop();
                double Result = 0;

                if (EvalQueue.Peek()[0] == '^') {Result = Power(Operand1,Operand2);}
                else if (EvalQueue.Peek()[0] == '*') {Result = Operand1 * Operand2;}
                else if (EvalQueue.Peek()[0] == '/') {Result = Operand1 / Operand2;}
                else if (EvalQueue.Peek()[0] == '+') {Result = Operand1 + Operand2;}
                else if (EvalQueue.Peek()[0] == '-') {Result = Operand1 - Operand2;}

                AnswerStack.Push(Result);
                EvalQueue.Dequeue();
            }
        }
    }

    static double Power(double Operand1,double operand2)
    {
        double Result = Operand1;
        
        if (operand2 == 0)
        {
            return 1;
        }

        for (int i = 2; i <= operand2; i++)
        {
            Result *= Operand1;
        }
        
        return Result;
    }
    static int GetPresidence(char Operation)
    {
        if (Operation == '(') {return 4;}
        else if (Operation == '^') {return 3;}
        else if (Operation == '*' || Operation == '/') {return 2;}
        else if (Operation == '+' || Operation == '-') {return 1;}
        else {return - 1;}
    }
}