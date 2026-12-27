using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenEXR → Sun Raster.</summary>
public sealed class ExrToRasLogic : ConversionPairLogicBase
{
    public override string From => "exr";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenEXR to Sun Raster";
}
