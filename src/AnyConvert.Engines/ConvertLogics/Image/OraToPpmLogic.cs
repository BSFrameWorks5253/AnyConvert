using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenRaster → PPM.</summary>
public sealed class OraToPpmLogic : ConversionPairLogicBase
{
    public override string From => "ora";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenRaster to PPM";
}
