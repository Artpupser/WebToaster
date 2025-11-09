using System.Diagnostics;

namespace WebToaster;

internal static class IoService
{
    public static readonly string RootDir = $"{AppDomain.CurrentDomain.BaseDirectory}/";
    public static string BuildPath(string name) => RootDir + name;
    public static void WriteFileIn(string content, string name)
    {
        var path = BuildPath(name);
        File.WriteAllText(path, content);
    }

    public static void AppendFileIn(string content, string name)
    {
        var path = BuildPath(name);
        File.AppendAllText(path, content);
    }
    public static string ReadFileIn(string name)
    {
        var path = BuildPath(name);
        return File.ReadAllText(path);
    }

    public static bool FileIsEmptyIn(string name)
    {
        var path = BuildPath(name);
        var content = File.ReadAllText(path);
        return content.Length == 0;
    }
    public static IEnumerable<string> ReadLinesFileIn(string name)
    {
        var path = BuildPath(name);
        return File.ReadAllLines(path);
    }


    public static async Task OpenFileIn(string name)
    {

        var process = new Process()
        {
            StartInfo = new ProcessStartInfo()
            {
                FileName = BuildPath(name),
                UseShellExecute = true,
            }
        };

        try
        {
            process.Start();
            Console.WriteLine("Process success started");
            
            await process.WaitForExitAsync();
        }
        catch (Exception e)
        {
            Console.WriteLine($"Process failed to start!, {e}");
            throw;
        }
    }
}