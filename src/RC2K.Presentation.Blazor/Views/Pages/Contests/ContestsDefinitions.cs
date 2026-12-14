using RC2K.Presentation.Blazor.Views.Pages.Contests.Mfmi23;
using RC2K.Presentation.Blazor.Views.Pages.Contests.Mfmi24;
using RC2K.Presentation.Blazor.Views.Pages.Contests.Mfmi25;
using RC2K.Presentation.Blazor.Views.Pages.Contests.Mfmi26;

namespace RC2K.Presentation.Blazor.Views.Pages.Contests.Definitions;

public interface IContest
{
    string MainLink { get; }
    Dictionary<string, object> CustomProperties { get; }
    bool IsContestActive { get; }
}

public interface  IContest<out TParticipant> : IContest where TParticipant : IParticipant
{
    IEnumerable<TParticipant> Participants { get; }
}

public interface IParticipant
{
    string Name { get; }
    string Car { get; }
    Dictionary<string, object> CustomProperties { get; }
}

public class Constants
{
    public const string PdfManualLinkProperty = nameof(PdfManualLinkProperty);
    public const string NrProperty = nameof(NrProperty);
    public const string GroupProperty = nameof(GroupProperty);
    public const string DriverProfileProperty = nameof(DriverProfileProperty);
    public const string TeamProperty = nameof(TeamProperty);
}

public class MfmiParticipant : IParticipant
{
    public int Nr { get; }
    public string Name { get; }
    public string Car { get; }
    public Dictionary<string, object> CustomProperties { get; } = [];

    public MfmiParticipant(string name, string car, int nr)
    {
        Name = name;
        Car = car;
        Nr = nr;
        CustomProperties.Add(Constants.NrProperty, Nr);
    }
}

public class Mfmi26Participant : MfmiParticipant
{
    public int Group { get; }

    public Mfmi26Participant(string name, string car, int nr, int group)
        : base(name, car, nr)
    {
        Group = group;
        CustomProperties.Add(Constants.GroupProperty, Group);
    }
}

public class ContestsDefinitions
{
    private static readonly Lock _lock = new();
    public static ContestsDefinitions Instance 
    {
        get
        {
            if (field is null)
            {
                lock (_lock)
                {
                    return field ??= new();
                }
            }
            return field;
        } 
    }
    public Mfmi23Contest Mfmi23 { get; }
    public Mfmi24Contest Mfmi24 { get; }
    public Mfmi25Contest Mfmi25 { get; }
    public Mfmi26Contest Mfmi26 { get; }
    private ContestsDefinitions()
    {
        Mfmi23 = new();
        Mfmi24 = new();
        Mfmi25 = new();
        Mfmi26 = new();
    }
}
