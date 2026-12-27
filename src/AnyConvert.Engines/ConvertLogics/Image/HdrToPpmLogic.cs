using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Radiance HDR → PPM.</summary>
public sealed class HdrToPpmLogic : ConversionPairLogicBase
{
    public override string From => "hdr";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Radiance HDR to PPM";
}
