using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Photo CD → Sun Raster.</summary>
public sealed class PcdToRasLogic : ConversionPairLogicBase
{
    public override string From => "pcd";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Photo CD to Sun Raster";
}
