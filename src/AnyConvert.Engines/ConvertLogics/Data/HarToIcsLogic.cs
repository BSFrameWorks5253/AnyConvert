using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for HAR → iCalendar.</summary>
public sealed class HarToIcsLogic : ConversionPairLogicBase
{
    public override string From => "har";
    public override string To => "ics";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "HAR to iCalendar";
}
