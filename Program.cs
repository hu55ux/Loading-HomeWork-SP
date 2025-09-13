
var cts = new CancellationTokenSource();
var token = cts.Token;

int progress = 0;

ThreadPool.QueueUserWorkItem(state =>
{
    while (progress <= 100 && !token.IsCancellationRequested)
    {
        progress++;
        Thread.Sleep(100);
    }
});

while (true)
{
    Console.Clear();
    
    if (token.IsCancellationRequested)
    {
        Console.WriteLine("❌ Process was cancelled by user!");
        break;
    }

    if (progress > 100)
    {

        Console.WriteLine("Process completed successfully!");
        break;
    }

    Console.WriteLine("Process running... (Press ESC to cancel)\n");
    Console.WriteLine($"Loading: {progress}%");

    if (Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.Escape)
    {
        cts.Cancel();
    }
    Thread.Sleep(100);

}

Console.WriteLine("Press ENTER to finish program.");
Console.ReadLine();