using System.IO;
using System.Text.Json;

namespace WinMD.Services;

/// <summary>
/// Decides when to ask once, politely, for a rating in the Microsoft Store: only in the Store build, only after
/// the app has been used for a while, at most twice, and never again after "Rate" or "No thanks".
/// State lives in its own small file next to settings.json.
/// </summary>
public static class RatePrompt
{
    private const int FirstAskAfterLaunches = 5;
    private const int MinDaysOfUse = 3;
    private const int AskAgainAfterLaunches = 10;
    private const int MaxAsks = 2;

    private sealed class State
    {
        public DateTime FirstLaunch { get; set; }
        public int LaunchesSinceAsk { get; set; }
        public int Asks { get; set; }
        public bool Done { get; set; }
    }

    private static string FilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "WinMD", "rating.json");

    /// <summary>Counts this launch and says whether to ask now.</summary>
    public static bool CountLaunchAndShouldAsk()
    {
        var s = Load();
        if (s.FirstLaunch == default)
            s.FirstLaunch = DateTime.UtcNow;
        s.LaunchesSinceAsk++;
        Save(s);

        if (s.Done || s.Asks >= MaxAsks)
            return false;
        var needed = s.Asks == 0 ? FirstAskAfterLaunches : AskAgainAfterLaunches;
        return s.LaunchesSinceAsk >= needed && DateTime.UtcNow - s.FirstLaunch >= TimeSpan.FromDays(MinDaysOfUse);
    }

    /// <summary>Records the answer: <paramref name="finished"/> is true for "Rate" and "No thanks".</summary>
    public static void Answered(bool finished)
    {
        var s = Load();
        s.Asks++;
        s.LaunchesSinceAsk = 0;
        s.Done |= finished;
        Save(s);
    }

    private static State Load()
    {
        try
        {
            if (File.Exists(FilePath))
                return JsonSerializer.Deserialize<State>(File.ReadAllText(FilePath)) ?? new State();
        }
        catch { /* damaged or unreadable file: start over */ }
        return new State();
    }

    private static void Save(State s)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(s));
        }
        catch { /* saving is optional */ }
    }
}
