using System.Text;
using CampusPortalAutoLogin.Core.Models;
using CampusPortalAutoLogin.Core.Network;
using CampusPortalAutoLogin.Core.Protocol;

Console.OutputEncoding = Encoding.UTF8;
if (args.Length == 0 || args is ["--help"] or ["-h"])
{
    Console.WriteLine("""
        紫金学院校园网
          status                  检查校园网认证状态
          login [运营商]           需要认证时登录一次，默认中国联通
        运营商可填 unicom、mobile、telecom、campus。
        交互模式在终端输入账号密码，密码不回显。
        无人值守时由调用方提供 CAMPUS_USER_ID 和 CAMPUS_PASSWORD。
        """);
    return 0;
}

var provider = args.Length == 2 ? args[1] : "unicom";
if (!(args is ["status"] || (args[0] == "login" && args.Length <= 2
    && provider is "unicom" or "mobile" or "telecom" or "campus")))
{
    Console.Error.WriteLine("命令或运营商无效。用 --help 查看用法。");
    return 64;
}

using var cancellation = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cancellation.Cancel();
};

var flow = new EportalLoginFlow(new QuietLog(), EportalLoginFlow.ZijinPortal);
const int timeoutSeconds = 5;
try
{
    var status = await flow.CheckCampusAsync(timeoutSeconds, cancellation.Token);
    Console.WriteLine(status.Message);
    if (status.State == ProbeState.Online) return 0;
    if (args[0] == "status" || status.State != ProbeState.CaptivePortal)
        return status.State == ProbeState.CaptivePortal ? 2 : 1;

    var username = Environment.GetEnvironmentVariable("CAMPUS_USER_ID");
    var password = Environment.GetEnvironmentVariable("CAMPUS_PASSWORD");
    if (!Console.IsInputRedirected)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            Console.Write("校园网账号（身份证号）：");
            username = Console.ReadLine()?.Trim();
        }
        if (string.IsNullOrEmpty(password))
        {
            Console.Write("校园网密码：");
            password = ReadPassword(cancellation.Token);
            Console.WriteLine();
        }
    }
    if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
    {
        Console.Error.WriteLine("请在终端输入凭据，或由调用方提供凭据环境变量。");
        return 64;
    }

    var result = await flow.ExecuteAsync(new(username, password, provider), timeoutSeconds, null, cancellation.Token);
    Console.WriteLine(result.Message);
    if (result.State == LoginState.CaptchaRequired)
        Console.WriteLine("请使用系统弹出的校园网登录页人工完成认证。");
    return result.State switch
    {
        LoginState.Success or LoginState.Online => 0,
        LoginState.CaptchaRequired => 2,
        LoginState.Cancelled => 130,
        _ => 1
    };
}
catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
{
    return 130;
}

static string ReadPassword(CancellationToken token)
{
    var password = new StringBuilder();
    while (true)
    {
        token.ThrowIfCancellationRequested();
        var key = Console.ReadKey(intercept: true);
        if (key.Key == ConsoleKey.Enter) return password.ToString();
        if (key.Key == ConsoleKey.Backspace && password.Length > 0) password.Length--;
        if (!char.IsControl(key.KeyChar)) password.Append(key.KeyChar);
    }
}

sealed class QuietLog : ILogSink
{
    public void Write(LogLevel level, string source, string message) { }
    public void Clear() { }
}
