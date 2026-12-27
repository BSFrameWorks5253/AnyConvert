using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Aseprite → Sun Raster.</summary>
public sealed class AsepriteToRasLogic : ConversionPairLogicBase
{
    public override string From => "aseprite";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Aseprite to Sun Raster";
}
