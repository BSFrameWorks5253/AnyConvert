using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for RIS references → JSON Lines.</summary>
public sealed class RisToJsonlLogic : ConversionPairLogicBase
{
    public override string From => "ris";
    public override string To => "jsonl";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "RIS references to JSON Lines";
}
