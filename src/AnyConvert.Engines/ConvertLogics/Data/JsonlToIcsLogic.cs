using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for JSON Lines → iCalendar.</summary>
public sealed class JsonlToIcsLogic : ConversionPairLogicBase
{
    public override string From => "jsonl";
    public override string To => "ics";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "JSON Lines to iCalendar";
}
