namespace RC2K.Presentation.Blazor.ViewModels;

/// <summary>
/// One driver's times for <see cref="Components.ComparisonPlot"/>, in the same order as the plot's stage labels.
/// </summary>
public record ComparisonPlotSeries(string Name, IReadOnlyList<TimeSpan?> Times);
