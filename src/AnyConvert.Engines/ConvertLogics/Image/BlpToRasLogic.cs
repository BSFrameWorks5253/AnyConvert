using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Blizzard Texture (BLP) → Sun Raster.</summary>
public sealed class BlpToRasLogic : ConversionPairLogicBase
{
    public override string From => "blp";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Blizzard Texture (BLP) to Sun Raster";
}
