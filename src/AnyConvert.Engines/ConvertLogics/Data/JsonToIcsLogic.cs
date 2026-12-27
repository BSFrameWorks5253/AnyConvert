using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for JSON → iCalendar.</summary>
public sealed class JsonToIcsLogic : ConversionPairLogicBase
{
    public override string From => "json";
    public override string To => "ics";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "JSON to iCalendar";
}
