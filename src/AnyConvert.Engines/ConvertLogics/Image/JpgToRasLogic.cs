using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPG → Sun Raster.</summary>
public sealed class JpgToRasLogic : ConversionPairLogicBase
{
    public override string From => "jpg";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPG to Sun Raster";
}
