using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Property list → iCalendar.</summary>
public sealed class PlistToIcsLogic : ConversionPairLogicBase
{
    public override string From => "plist";
    public override string To => "ics";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Property list to iCalendar";
}
