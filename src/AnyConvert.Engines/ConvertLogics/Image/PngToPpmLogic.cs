using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PNG → PPM.</summary>
public sealed class PngToPpmLogic : ConversionPairLogicBase
{
    public override string From => "png";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PNG to PPM";
}
