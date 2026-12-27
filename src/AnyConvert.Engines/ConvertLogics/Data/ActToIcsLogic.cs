using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for ACT (Adobe Color Table) → iCalendar.</summary>
public sealed class ActToIcsLogic : ConversionPairLogicBase
{
    public override string From => "act";
    public override string To => "ics";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "ACT (Adobe Color Table) to iCalendar";
}
