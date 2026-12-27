using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for RIS references → iCalendar.</summary>
public sealed class RisToIcsLogic : ConversionPairLogicBase
{
    public override string From => "ris";
    public override string To => "ics";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "RIS references to iCalendar";
}
