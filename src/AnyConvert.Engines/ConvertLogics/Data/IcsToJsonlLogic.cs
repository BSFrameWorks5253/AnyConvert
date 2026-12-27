using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for iCalendar → JSON Lines.</summary>
public sealed class IcsToJsonlLogic : ConversionPairLogicBase
{
    public override string From => "ics";
    public override string To => "jsonl";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "iCalendar to JSON Lines";
}
