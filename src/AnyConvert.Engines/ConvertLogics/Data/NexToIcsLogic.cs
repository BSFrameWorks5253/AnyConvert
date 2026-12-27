using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for NEXUS → iCalendar.</summary>
public sealed class NexToIcsLogic : ConversionPairLogicBase
{
    public override string From => "nex";
    public override string To => "ics";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "NEXUS to iCalendar";
}
