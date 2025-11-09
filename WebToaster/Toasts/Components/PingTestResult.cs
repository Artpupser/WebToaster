namespace WebToaster.Toasts.Components;
public readonly struct PingTestResult(float avg, int max, int min, int count, string host)
{
    public float Avg { get; } = avg;
    public int Max { get; } = max;
    public int Min { get; } = min;
    public int Count { get; } = count;
    public string Host { get; } = host;
}