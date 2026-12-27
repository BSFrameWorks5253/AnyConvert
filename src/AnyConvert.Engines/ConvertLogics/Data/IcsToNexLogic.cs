using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for iCalendar → NEXUS.</summary>
public sealed class IcsToNexLogic : ConversionPairLogicBase
{
    public override string From => "ics";
    public override string To => "nex";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "iCalendar to NEXUS";
}
