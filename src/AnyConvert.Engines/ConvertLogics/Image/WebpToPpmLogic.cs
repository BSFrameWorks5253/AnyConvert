using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WEBP → PPM.</summary>
public sealed class WebpToPpmLogic : ConversionPairLogicBase
{
    public override string From => "webp";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WEBP to PPM";
}
