using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIF → PPM.</summary>
public sealed class GifToPpmLogic : ConversionPairLogicBase
{
    public override string From => "gif";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIF to PPM";
}
