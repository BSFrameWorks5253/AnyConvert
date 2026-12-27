using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Radiance HDR → JPEG XL.</summary>
public sealed class HdrToJxlLogic : ConversionPairLogicBase
{
    public override string From => "hdr";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Radiance HDR to JPEG XL";
}
