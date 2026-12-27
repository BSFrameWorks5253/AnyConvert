using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for PAL (color palette) → JSON.</summary>
public sealed class PalToJsonLogic : ConversionPairLogicBase
{
    public override string From => "pal";
    public override string To => "json";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "PAL (color palette) to JSON";
}
