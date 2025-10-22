namespace ClassLibrary2;


public delegate int MathOperation(int a, int b);

public class GoodCalculator
{
    public int Add(int a, int b) => a + b;
    
    public int Subtract(int a , int b) => a - b;

    public void PerformCalculation(int x, int y, Func<int, int, int> operation)
    {
        var result = operation(x, y);
        Console.WriteLine($"Result: {result}");
    }
}