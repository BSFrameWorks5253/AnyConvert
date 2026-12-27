using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for AVIF → PPM.</summary>
public sealed class AvifToPpmLogic : ConversionPairLogicBase
{
    public override string From => "avif";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "AVIF to PPM";
}
