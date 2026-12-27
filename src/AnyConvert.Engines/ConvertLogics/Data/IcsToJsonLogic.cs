using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for iCalendar → JSON.</summary>
public sealed class IcsToJsonLogic : ConversionPairLogicBase
{
    public override string From => "ics";
    public override string To => "json";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "iCalendar to JSON";
}
