using System;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        // 2. 
        try
        {
            await ErrorAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка: " + ex.Message);
        }

        // 3
        try
        {
            Task t1 = Task.Run(() => throw new Exception("Ошибка 1"));
            Task t2 = Task.Run(() => throw new Exception("ошибка 2"));

            Task.WaitAll(t1, t2);
        }
        catch (AggregateException ex)
        {
            foreach (var e in ex.InnerExceptions)
                Console.WriteLine("Aggregate: " + e.Message);
        }

        // 4 и 5
        var cts = new CancellationTokenSource();

        var longTask = LongOperationAsync(cts.Token);

        Task.Run(async () =>
        {
            await Task.Delay(3000);
            cts.Cancel();
        });

        try
        {
            await longTask;
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Операция была отменена!");
        }

        // 6. 
        await Task.WhenAll(
            DownloadAsync("file1"),
            DownloadAsync("file2"),
            DownloadAsync("file3")
        );

        // 7. 
        try
        {
            await Task.WhenAll(
                DownloadAsync("file1"),
                DownloadWithErrorAsync("file2"),
                DownloadAsync("file3")
            );
        }
        catch (Exception ex)
        {
            Console.WriteLine("Скачать не получилось : " + ex.Message);
        }

        // 8
        var cts2 = new CancellationTokenSource();

        var tasks = new[]
        {
            DownloadWithCancelAsync("file1", cts2.Token),
            DownloadWithCancelAsync("file2", cts2.Token),
            DownloadWithCancelAsync("file3", cts2.Token)
        };

        Task.Run(async () =>
        {
            await Task.Delay(2000);
            cts2.Cancel();
        });

        try
        {
            await Task.WhenAll(tasks);
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Абсолютно все скачивания были отклонены ");
        }
    }

    // 2
    static async Task ErrorAsync()
    {
        await Task.Delay(1000);
        throw new InvalidOperationException("пу-пу-пу чтото не работает ");
    }

    // 4
    static async Task LongOperationAsync(CancellationToken token)
    {
        for (int i = 1; i <= 10; i++)
        {
            token.ThrowIfCancellationRequested();
            Console.WriteLine($"Шаг {i}");
            await Task.Delay(500);
        }
    }

    // 6
    static async Task DownloadAsync(string name)
    {
        var rnd = new Random();
        int delay = rnd.Next(1000, 3000);

        await Task.Delay(delay);
        Console.WriteLine($"{name} скачено");
    }

    // 7
    static async Task DownloadWithErrorAsync(string name)
    {
        await Task.Delay(1500);
        throw new Exception($"{name} не скачалось");
    }

    // 8
    static async Task DownloadWithCancelAsync(string name, CancellationToken token)
    {
        for (int i = 0; i < 5; i++)
        {
            token.ThrowIfCancellationRequested();
            await Task.Delay(500);
        }
        Console.WriteLine($"{name} получилось скачать");
    }
}