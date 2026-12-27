using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DDS → Sun Raster.</summary>
public sealed class DdsToRasLogic : ConversionPairLogicBase
{
    public override string From => "dds";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DDS to Sun Raster";
}
