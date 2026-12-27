using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Final Cut Pro XML → iCalendar.</summary>
public sealed class FcpxmlToIcsLogic : ConversionPairLogicBase
{
    public override string From => "fcpxml";
    public override string To => "ics";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Final Cut Pro XML to iCalendar";
}
