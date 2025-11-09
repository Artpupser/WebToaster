namespace WebToaster.Toasts.Components;

public readonly struct PingResult(int ms, string host)
{
    public static PingResult BadPing => new PingResult(-1, "Bad ping");
    public int Ms { get; } = ms;
    public string Host { get; } = host;
}