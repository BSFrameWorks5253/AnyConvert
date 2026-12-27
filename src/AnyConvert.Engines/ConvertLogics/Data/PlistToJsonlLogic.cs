using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Property list → JSON Lines.</summary>
public sealed class PlistToJsonlLogic : ConversionPairLogicBase
{
    public override string From => "plist";
    public override string To => "jsonl";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Property list to JSON Lines";
}
