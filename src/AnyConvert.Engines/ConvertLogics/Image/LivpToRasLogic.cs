using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Live Photo (LIVP) → Sun Raster.</summary>
public sealed class LivpToRasLogic : ConversionPairLogicBase
{
    public override string From => "livp";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Live Photo (LIVP) to Sun Raster";
}
