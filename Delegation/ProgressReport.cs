namespace Delegation;


public delegate void ProgressReporter(int percentComplete);


public class DataProcessor
{
    private readonly ProgressReporter _reporter;

    public DataProcessor (ProgressReporter reporter)
    {
        _reporter = reporter;
    }
    
    public async Task ProcessData(int dataSize)
    {
        for (int i = 0; i < dataSize; i++)
        {
            await Task.Delay(100);

            if (i % 10 != 0)
            {
                continue;
            }
            
            var percentComplete = (int)((float)i / dataSize * 100);
            _reporter(percentComplete);
           
        }   
        
        _reporter(100);
        Console.WriteLine("Processing complete!");
    }
}