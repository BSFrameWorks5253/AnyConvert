using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Radiance HDR → AVIF.</summary>
public sealed class HdrToAvifLogic : ConversionPairLogicBase
{
    public override string From => "hdr";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Radiance HDR to AVIF";
}
