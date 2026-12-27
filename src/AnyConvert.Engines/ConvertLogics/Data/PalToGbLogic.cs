using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for PAL (color palette) → GenBank.</summary>
public sealed class PalToGbLogic : ConversionPairLogicBase
{
    public override string From => "pal";
    public override string To => "gb";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "PAL (color palette) to GenBank";
}
