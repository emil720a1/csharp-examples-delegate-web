using Delegation;

namespace ClassLibrary2;


class Program
{
    
    static async Task Main(string[] args)
    {
        var goodCalc = new GoodCalculator();
        
        goodCalc.PerformCalculation(10, 5, (a, b) => a + b);
        goodCalc.PerformCalculation(10, 5, (a, b) => a - b);
        goodCalc.PerformCalculation(10, 5, (a, b) => a * b);





        var users = new List<User>
        {
            new User
            {
                Id = 1,
                Name = "Alice",
                Email = "alice@a.com"
            },
            new User
            {
                Id = 2,
                Name = "Bob",
                Email = "bob@b.com"
            }
        };
        var processor = new GoodUserProcessor();
        
        
        // 1. Send message
        processor.ProcessUsers(users, user => Console.WriteLine($"Sending email to {user.Email}..."));
        
        // 2. Deactivate users
        processor.ProcessUsers(users, user => user.IsActive = false);
        
        // 3. Print report
        processor.ProcessUsers(users, user => Console.WriteLine($"ID: {user.Id}, Name: {user.Name}, Active: {user.IsActive}"));
        
        // 4. Add new action
        processor.ProcessUsers(users, user => Console.WriteLine($"Archiving user {user.Name}..."));
        
        
        
        
        
        
        
        // -----------------------------------------------------




        var numbers = new List<int>
        {
            1,
            5,
            12,
            15,
            20,
            25,
            30,
            35,
            40,
            45,
            50,
            55,
        };

        var finder = new GoodNumberFinder();
        
        var evenNumbers = finder.FindNumbers(numbers, num => num % 2 == 0);
        
        var oddNumbers = finder.FindNumbers(numbers, num => num % 2 != 0);
        
        var greaterThanTen = finder.FindNumbers(numbers, num => num > 10);
        
        var divisibleByThree = finder.FindNumbers(numbers, num => num % 3 == 0);
        
        
        
        
        
        
        
        
        
        
        
        // ----------------------------------------------------------------

       
        
        var dataProcessor = new DataProcessor((percent) =>
        {
            Console.CursorLeft = 0;
            var bars = percent / 10;
            var progressBar = "[" + new string('=', bars) + new string('-', 10 - bars) + "]";
            Console.Write($"{progressBar} {percent}% Complete");
        });
        await dataProcessor.ProcessData(100);

    }
    
}