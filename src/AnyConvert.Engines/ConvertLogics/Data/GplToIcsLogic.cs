using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for GPL (GIMP palette) → iCalendar.</summary>
public sealed class GplToIcsLogic : ConversionPairLogicBase
{
    public override string From => "gpl";
    public override string To => "ics";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "GPL (GIMP palette) to iCalendar";
}
