namespace ClassLibrary2;

public delegate int OperationDelegate(int a, int b);

public class BadCalculator
{
    private int Add(int a, int b) => a + b;
    
    private int Subtract(int a , int b) => a - b;
    

    public void PerformCalculation(int a, int b, OperationDelegate operation)
    {
        var result = operation;
        
        Console.WriteLine($"Result of {operation}: {result}");
    }

}

public interface IOperation
{
    public int Calculate(int a, int b);
}