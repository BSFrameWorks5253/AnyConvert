using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for PAL (color palette) → JSON Lines.</summary>
public sealed class PalToJsonlLogic : ConversionPairLogicBase
{
    public override string From => "pal";
    public override string To => "jsonl";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "PAL (color palette) to JSON Lines";
}
