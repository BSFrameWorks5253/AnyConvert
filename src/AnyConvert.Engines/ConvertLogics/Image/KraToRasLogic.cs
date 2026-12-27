using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Krita (KRA) → Sun Raster.</summary>
public sealed class KraToRasLogic : ConversionPairLogicBase
{
    public override string From => "kra";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Krita (KRA) to Sun Raster";
}
