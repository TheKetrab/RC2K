using RC2K.DomainModel;
using RC2K.Extensions;
using System.Globalization;

namespace RC2K.Utils;

public static class Utils
{
    public static readonly TimeSpan TimeSpanNaValue = TimeSpan.FromHours(20);

    public static readonly long TimeNaValueCentiseconds = TimeSpanNaValue.ToCentiseconds();

    public static int TimeOnlyToCentiseconds(TimeOnly time) => time.ToCentiseconds();

    public static TimeOnly CentisecondsToTimeOnly(int centiseconds) => centiseconds.ToTimeOnly();

    public static long TimeSpanToCentiseconds(TimeSpan time) => time.ToCentiseconds();

    public static TimeSpan CentisecondsToTimeSpan(long centiseconds) => centiseconds.ToTimeSpan();

    public static string DateTimeToString(DateTime dt) =>
        dt.ToString("dd/MM/yyyy");

    public static DateTime StringToDateTime(string str) =>
        DateTime.ParseExact(str, "dd/MM/yyyy", CultureInfo.InvariantCulture);

    public static char DirectionToChar(Direction direction) => direction switch
    {
        Direction.Simulation => 's',
        Direction.Arcade => 'a',
        _ => throw new ArgumentException($"Invalid direction value {direction}", nameof(direction))
    };

    public static Direction CharToDirection(char c) => c switch
    {
        's' => Direction.Simulation,
        'a' => Direction.Arcade,
        _ => throw new ArgumentException($"Invalid c value {c}", nameof(c))
    };

    public static Proof DeserializeProof(string str)
    {
        int idx = str.IndexOf('|');
        if (idx != 1)
        {
            return new Proof() { Url = str };
        }

        ProofType type = str[0] switch
        {
            'i' => ProofType.Image,
            't' => ProofType.Twitch,
            'y' => ProofType.Youtube,
            'r' => ProofType.Replay,
            _ => ProofType.Unknown
        };

        return new Proof() { Url = str.Substring(2), Type = type };
    }

    public static string SerializeProof(Proof proof) =>
        $"{(char)proof.Type}|{proof.Url}";

    public static List<(TItem item, int rank)> CalculateRanked<TItem,TKey>(List<IGrouping<TKey, TItem>> itemsByKey)
    {
        List<(TItem item, int rank)> ranked = [];

        int rank = 0;
        foreach (var g in itemsByKey)
        {
            ranked.AddRange(g.Select(x => (x, rank)));
            rank += g.Count();
        }

        return ranked;
    }
}
