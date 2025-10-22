namespace WebApplication;

public class DatabaseService
{
    private readonly DatabaseServiceOptions _options;

    public DatabaseService(DatabaseServiceOptions options)
    {
        _options = options;
    }

    public void Connect()
    {
        if (string.IsNullOrEmpty(_options.ConnectionString))
        {
            Console.WriteLine("[DatabaseService]: Cannot connect! Connection string is not set.");
        }
        else
        {
            Console.WriteLine($"[DatabaseService]: Connecting with '{_options.ConnectionString}'...");
        }
    }
    
}

public class DatabaseServiceOptions
{
    public string ConnectionString { get; set; } = string.Empty;
    
    public int Timeout { get; set; }
}

public class DatabaseOptionsBuilder
{
    private readonly DatabaseServiceOptions _options = new();

    public DatabaseOptionsBuilder UseConnectionString(string connectionString)
    {
        _options.ConnectionString = connectionString;
        return this;
    }

    public DatabaseOptionsBuilder SetCommandTimeout(int seconds)
    {
        _options.Timeout = seconds;
        return this;
    }

    public DatabaseServiceOptions Options => _options;
}