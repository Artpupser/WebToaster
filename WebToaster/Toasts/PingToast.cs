using System.Diagnostics;
using System.Text;
using WebToaster.Toasts.Components;

namespace WebToaster.Toasts;

internal sealed class PingToast
{
    private const string LogFileName = "log.log";
    private readonly TimeSpan _timeout;
    public PingToast()
    {
        _timeout = TimeSpan.FromSeconds(10);
        Log($"START WEB TOASTER <{DateTime.Now}>");
    }

    public void Log(string message)
    {
        var content = $"[{DateTime.Now}] {message}\n";
        Console.Write(content);
        IoService.AppendFileIn(content, LogFileName);
    }

    public async Task MegaMetrics(IEnumerable<string> hosts, string metricName, int countTests, int pingColumn)
    {
        Log("Start metrics, wait...");
        var sb = new StringBuilder(capacity:(int)Math.Pow(2, 16));
        sb.Append($" < ------ {metricName.ToUpper()} ------ >\n");
        var myIp = await GetIp();
        sb.Append($"My ip: {myIp}\n");
        var testsResults = new List<PingTestResult>();
        foreach (var host in hosts)
        {
            Log($"Push {host}");
            var index = 0;
            sb.AppendLine($"{host} >".PadRight(110, '-'));
            sb.Append($"< PING RESULTS >");
            var result = (await PingTests(countTests, host, 2000)).ToList();
            foreach (var ping in result)
            {
                if (index % pingColumn == 0)
                    sb.Append('\n');
                sb.Append($"{ping.Ms}ms\t");
                index++;
            }

            if (result.Count == 0)
            {
                continue;
            }
            var avg = (float)result.Average(x => x.Ms);
            var max =  result.Max(x => x.Ms);
            var min =  result.Min(x => x.Ms);
            sb.Append($"\navg: {avg}, max: {max}, min: {min}\n");
            sb.AppendLine("".PadRight(110, '-'));
            testsResults.Add(new PingTestResult(avg,max,min,countTests, host));
        }
        sb.AppendLine($"{"host".PadRight(60)}{"avg".PadRight(20)}{"max".PadRight(10)}{"min".PadRight(10)}{"count".PadRight(10)}");
        foreach (var tr in testsResults)
        {
            sb.AppendLine($"{$"{tr.Host}".PadRight(60)}{$"{tr.Avg}".PadRight(20)}{$"{tr.Max}".PadRight(10)}{$"{tr.Min}".PadRight(10)}{$"{tr.Count}".PadRight(10)}");
        }
        sb.AppendLine("".PadRight(110, '-'));
        sb.AppendLine(GetMetricInfo(testsResults));
        sb.AppendLine("".PadRight(110, '-'));
        IoService.WriteFileIn(sb.ToString(),$"{metricName}.txt");
    }

    public string GetMetricInfo(List<PingTestResult> results)
    {
        var avgMin = results.Select(x => (x.Host, x.Avg)).MinBy(x => x.Avg);
        var avgMax = results.Select(x => (x.Host, x.Avg)).MaxBy(x => x.Avg);
        var minMin = results.Select(x => (x.Host, x.Min)).MinBy(x => x.Min);
        var minMax = results.Select(x => (x.Host, x.Min)).MaxBy(x => x.Min);
        var maxMin = results.Select(x => (x.Host, x.Max)).MinBy(x => x.Max);
        var maxMax = results.Select(x => (x.Host, x.Max)).MaxBy(x => x.Max);
        return $"AVG >\n\tAvg: {results.Average(x => x.Avg)}\n\tMin: {avgMin.Host} -> {avgMin.Avg}\n\tMax: {avgMax.Host} -> {avgMax.Avg}\n" +
               $"MIN >\n\tAvg: {results.Average(x => x.Min)}\n\tMin: {minMin.Host} -> {minMin.Min}\n\tMax: {minMax.Host} -> {minMax.Min}\n" +
               $"MAX >\n\tAvg: {results.Average(x => x.Max)}\n\tMin: {maxMin.Host} -> {maxMin.Max}\n\tMax: {maxMax.Host} -> {maxMax.Max}\n" +
               $"COUNT > {results.Sum(x => x.Count)}";
    }
    public async Task<IEnumerable<PingResult>> PingTestsParallel(int count, string host)
    {
        var pingMetrics = new List<PingResult>();
        Parallel.For(0, count, _ =>
        {
            var task = PingTest(new Uri($"https://{host}/"));
            task.Wait();
            pingMetrics.Add(task.Result);
        });
        while (pingMetrics.Count != count)
        {
            await Task.Delay(100);
        }
        pingMetrics = pingMetrics.Where(pingResult => pingResult.Ms != -1).ToList();
        return pingMetrics;
    }
    public async Task<IEnumerable<PingResult>> PingTests(int count, string host, int waitMaxMs)
    {
        var pingMetrics = new List<PingResult>();
        for (var i = 0; i < count; i++)
        {
            var task = PingTest(new Uri($"https://{host}/"));
            await task;
            pingMetrics.Add(task.Result);   
            Log($"Ping №{i + 1}: {host} -> {task.Result.Ms}ms");
            await Task.Delay(Random.Shared.Next(100, waitMaxMs));
        }
        pingMetrics = pingMetrics.Where(pingResult => pingResult.Ms != -1).ToList();
        return pingMetrics;
    }
    public async Task<string> GetIp()
    {
        var http = new HttpClient()
        {
            Timeout = _timeout,
        };
        var ipAddress = await http.GetStringAsync("https://api.ipify.org");
        Log($"IpAddress: {ipAddress}");
        http.Dispose();
        return ipAddress;
    }
    public async Task<PingResult> PingTest(Uri uri)
    {
        var http = new HttpClient()
        {
            Timeout = _timeout,
        };
        var stopwatch = new Stopwatch() ;
        try
        {
            stopwatch.Restart();
            await http.GetAsync(uri);
            stopwatch.Stop();
            //Log($"{uri}, ping: {stopwatch.ElapsedMilliseconds}ms");
            return new PingResult((int)stopwatch.ElapsedMilliseconds, uri.Host);
        }
        catch (Exception e)
        {
            Log($"ERROR: {e.Message}");
            return PingResult.BadPing;
        }
    }
}