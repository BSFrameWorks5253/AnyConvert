using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for PAL (color palette) → ACT (Adobe Color Table).</summary>
public sealed class PalToActLogic : ConversionPairLogicBase
{
    public override string From => "pal";
    public override string To => "act";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "PAL (color palette) to ACT (Adobe Color Table)";
}
