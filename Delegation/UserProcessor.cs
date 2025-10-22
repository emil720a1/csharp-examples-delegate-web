namespace Delegation;

public class User
{
    public int Id { get; set; }
    
    public string Name { get; set; }
    
    public string Email { get; set; }
    
    public bool IsActive { get; set; }
}

public class BadUserProcessor
{
    public void SendWelcomeEmails(List<User> users)
    {
        foreach (var user in users)
        {
            Console.WriteLine($"Simulating sending welcome email to {user.Email}...");
        }
    }

    public void DeactivateUsers(List<User> users)
    {
        foreach (var user in users)
        {
            user.IsActive = false;
        }
        Console.WriteLine("All users have been deactivated.");
    }


    public void PrintUserReport(List<User> users)
    {
        foreach (var user in users)
        {
            Console.WriteLine($"ID: {user.Id}, Name: {user.Name}, Email: {user.Email}, IsActive: {user.IsActive}");
        }
    }
}


public delegate void UserAction(User user);

public class GoodUserProcessor
{
    public void ProcessUsers(List<User> users, Action<User>? userAction)
    {
        foreach (var user in users)
        {
            userAction?.Invoke(user);
        }
    }
}