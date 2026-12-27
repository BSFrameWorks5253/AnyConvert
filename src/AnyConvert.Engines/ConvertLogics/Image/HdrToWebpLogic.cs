using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Radiance HDR → WEBP.</summary>
public sealed class HdrToWebpLogic : ConversionPairLogicBase
{
    public override string From => "hdr";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Radiance HDR to WEBP";
}
