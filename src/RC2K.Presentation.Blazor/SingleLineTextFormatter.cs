namespace RC2K.Presentation.Blazor;

using System.IO;
using Serilog;
using Serilog.Events;
using Serilog.Formatting;
using Serilog.Formatting.Display;

public sealed class SingleLineTextFormatter : ITextFormatter
{
    private readonly MessageTemplateTextFormatter _inner;
    private readonly string _replacement;

    public SingleLineTextFormatter(
        string outputTemplate = "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff} {Level:u3}] {Message:lj} {Exception}",
        string replacement = " ")
    {
        _inner = new MessageTemplateTextFormatter(outputTemplate);
        _replacement = replacement;
    }

    public void Format(LogEvent logEvent, TextWriter output)
    {
        using var buffer = new StringWriter();
        _inner.Format(logEvent, buffer);

        var linearized = buffer.ToString()
            .Replace("\r\n", _replacement)
            .Replace("\n", _replacement)
            .Replace("\r", _replacement);

        output.WriteLine(linearized);
    }
}