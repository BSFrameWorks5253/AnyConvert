using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Sogou dictionary → iCalendar.</summary>
public sealed class ScelToIcsLogic : ConversionPairLogicBase
{
    public override string From => "scel";
    public override string To => "ics";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Sogou dictionary to iCalendar";
}
