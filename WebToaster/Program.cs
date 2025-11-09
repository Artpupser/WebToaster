using System.Text;
using WebToaster.Toasts;

namespace WebToaster;

internal static class Program
{
    static Program()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        if (OperatingSystem.IsWindows())
        {
            Console.CursorSize = 100;
            Console.ResetColor();
        }
        Console.CursorVisible = true;
        Console.Title = "PingToaster";
    }
    private static async Task Main(string[] args)
    {
        do
        {
            var hostsFileName = InputString("File name");
            var metricName = InputString("Metric name");
            var countTests = InputInt("Count pings on 1 host [1 < x < 100]", (v) => v < 100 && v > 0);
            while (IoService.FileIsEmptyIn(hostsFileName))
            {
                Console.WriteLine("File is empty! Write list hosts in file");
                await IoService.OpenFileIn(hostsFileName);
                await Task.Delay(1000);
            }
            var urls = IoService.ReadLinesFileIn(hostsFileName).ToList();
            var pingToast = new PingToast();
            await pingToast.MegaMetrics(urls, metricName, countTests, 5);
            Console.WriteLine("Press to continue...");
        } while (Console.ReadKey().Key != ConsoleKey.Q);
        await Task.CompletedTask;
    }
    private static string InputString(string prompt)
    {
        repeat:
        Console.Write($"[{prompt}] > ");
        var input = Console.ReadLine();
        if (string.IsNullOrEmpty(input))
        {
            goto repeat;
        }
        return input;
    }
    private static int InputInt(string prompt, Func<int, bool> validator)
    {
        repeat:
        Console.Write($"[{prompt}] > ");
        var input = Console.ReadLine();
        if (string.IsNullOrEmpty(input) || !int.TryParse(input, out var result) || !validator(result))
        {
            goto repeat;
        }
        return result;
    }
}