using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for HAR → JSON Lines.</summary>
public sealed class HarToJsonlLogic : ConversionPairLogicBase
{
    public override string From => "har";
    public override string To => "jsonl";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "HAR to JSON Lines";
}
