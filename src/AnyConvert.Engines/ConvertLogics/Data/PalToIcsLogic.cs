using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for PAL (color palette) → iCalendar.</summary>
public sealed class PalToIcsLogic : ConversionPairLogicBase
{
    public override string From => "pal";
    public override string To => "ics";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "PAL (color palette) to iCalendar";
}
