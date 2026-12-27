using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for PHYLIP → iCalendar.</summary>
public sealed class PhyToIcsLogic : ConversionPairLogicBase
{
    public override string From => "phy";
    public override string To => "ics";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "PHYLIP to iCalendar";
}
