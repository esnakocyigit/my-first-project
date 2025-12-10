using System.Runtime.InteropServices;

namespace KeepAwake;

internal static partial class Program
{
    private const int DefaultIntervalSeconds = 60;
    private const int DefaultDistancePixels = 2;
    private const int DefaultIdleThresholdSeconds = 5;

    private static readonly CancellationTokenSource Cts = new();

    private static int Main(string[] args)
    {
        Console.CancelKeyPress += (_, e) =>
        {
            e.Cancel = true;
            Cts.Cancel();
        };

        var options = ParseArgs(args);
        if (options == null)
        {
            PrintUsage();
            return 1;
        }

        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            Console.WriteLine("Warning: This build currently supports only Windows (user32.dll).\n" +
                              "Compile and run on Windows for actual cursor control.");
        }

        Console.WriteLine(
            $"KeepAwake started: interval={options.IntervalSeconds}s, distance={options.DistancePixels}px, " +
            $"idle-threshold={options.IdleThresholdSeconds}s.");
        RunLoop(options);
        Console.WriteLine("Stopped.");
        return 0;
    }

    private static void RunLoop(Options options)
    {
        while (!Cts.IsCancellationRequested)
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                if (options.IdleThresholdSeconds > 0 &&
                    GetIdleDurationMilliseconds() < options.IdleThresholdSeconds * 1000)
                {
                    if (!options.Silent)
                    {
                        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] recent activity detected, skipping nudge");
                    }
                }
                else if (GetCursorPos(out var pos))
                {
                    var newX = pos.X + options.DistancePixels;
                    SetCursorPos(newX, pos.Y);
                    Thread.Sleep(50);
                    SetCursorPos(pos.X, pos.Y);
                }
            }

            if (!options.Silent)
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] nudged mouse");
            }

            if (Cts.Token.WaitHandle.WaitOne(TimeSpan.FromSeconds(options.IntervalSeconds)))
            {
                break;
            }
        }
    }

    private static Options? ParseArgs(string[] args)
    {
        var interval = DefaultIntervalSeconds;
        var distance = DefaultDistancePixels;
        var silent = false;
        var idleThreshold = DefaultIdleThresholdSeconds;

        for (var i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "--interval":
                case "-i":
                    if (!TryParseNext(args, ref i, out interval)) return null;
                    break;
                case "--distance":
                case "-d":
                    if (!TryParseNext(args, ref i, out distance)) return null;
                    break;
                case "--silent":
                case "-s":
                    silent = true;
                    break;
                case "--idle-threshold":
                case "-t":
                    if (!TryParseNext(args, ref i, out idleThreshold)) return null;
                    break;
                case "--help":
                case "-h":
                    return null;
                default:
                    Console.WriteLine($"Unknown option: {args[i]}");
                    return null;
            }
        }

        if (interval <= 0 || distance <= 0 || idleThreshold < 0)
        {
            Console.WriteLine("interval and distance must be positive numbers; idle-threshold cannot be negative.");
            return null;
        }

        return new Options(interval, distance, idleThreshold, silent);
    }

    private static bool TryParseNext(string[] args, ref int index, out int value)
    {
        value = 0;
        if (index + 1 >= args.Length)
        {
            Console.WriteLine($"Missing value for {args[index]}.");
            return false;
        }

        if (!int.TryParse(args[index + 1], out value))
        {
            Console.WriteLine($"Invalid number for {args[index]}: {args[index + 1]}");
            return false;
        }

        index++;
        return true;
    }

    private static void PrintUsage()
    {
        Console.WriteLine("KeepAwake (Windows)\n" +
                          "Simulates small mouse nudges to avoid idle/away status.\n\n" +
                          "Usage: keepawake [-i seconds] [-d pixels] [-t seconds] [--silent]\n" +
                          "  -i, --interval        Seconds between nudges (default 60)\n" +
                          "  -d, --distance        Pixels to move horizontally (default 2)\n" +
                          "  -t, --idle-threshold  Skip nudges if recent input is below this idle time in seconds (default 5, 0=always move)\n" +
                          "  -s, --silent          Do not log each nudge\n" +
                          "  -h, --help            Show this help");
    }

    private static uint GetIdleDurationMilliseconds()
    {
        var info = new LastInputInfo { cbSize = (uint)Marshal.SizeOf<LastInputInfo>() };
        if (!GetLastInputInfo(ref info))
        {
            return 0;
        }

        var elapsed = Environment.TickCount - (int)info.dwTime;
        return elapsed >= 0 ? (uint)elapsed : 0; // Environment.TickCount can wrap
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Point
    {
        public int X;
        public int Y;
    }

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool GetCursorPos(out Point point);

    [LibraryImport("user32.dll")]
    private static partial bool SetCursorPos(int x, int y);

    [StructLayout(LayoutKind.Sequential)]
    private struct LastInputInfo
    {
        public uint cbSize;
        public uint dwTime;
    }

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool GetLastInputInfo(ref LastInputInfo lastInputInfo);

    private record Options(int IntervalSeconds, int DistancePixels, int IdleThresholdSeconds, bool Silent);
}
