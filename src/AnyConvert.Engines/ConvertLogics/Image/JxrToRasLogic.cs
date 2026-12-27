using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XR → Sun Raster.</summary>
public sealed class JxrToRasLogic : ConversionPairLogicBase
{
    public override string From => "jxr";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XR to Sun Raster";
}
