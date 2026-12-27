using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for iCalendar → PHYLIP.</summary>
public sealed class IcsToPhyLogic : ConversionPairLogicBase
{
    public override string From => "ics";
    public override string To => "phy";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "iCalendar to PHYLIP";
}
