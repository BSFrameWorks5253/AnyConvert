using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for GenBank → iCalendar.</summary>
public sealed class GbToIcsLogic : ConversionPairLogicBase
{
    public override string From => "gb";
    public override string To => "ics";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "GenBank to iCalendar";
}
