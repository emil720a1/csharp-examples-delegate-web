namespace Delegation;

public class BadNumberFinder
{
    public List<int> FindEvenNumbers(List<int> numbers)
    {
        var result = new List<int>();
        foreach (var num in numbers)
        {
            if (num % 2 == 0)
            {
                result.Add(num);
            }
        }

        return result;
    }



    public List<int> FindOddNumbers(List<int> numbers)
    {
        var result = new List<int>();
        foreach (var num in numbers)
        {
            if (num % 2 != 0)
            {
                result.Add(num);
            }
        }

        return result;
    }

    public List<int> FindNumbersGreaterThanTen(List<int> numbers)
    {
        var result = new List<int>();
        foreach (var num in numbers)
        {
            if (num > 10)
            {
                result.Add(num);
            }
        }
        return result;
    }
}

public delegate bool Predicate(int num);

public class GoodNumberFinder
{
    public List<int> FindNumbers(List<int> numbers, Predicate<int> predicate)
    {
        var result = new List<int>();
        foreach (var num in numbers)
        {
            if (predicate(num))
            {
                result.Add(num);
            }
        }
        return result;
    }
}