using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Radiance HDR → APNG.</summary>
public sealed class HdrToApngLogic : ConversionPairLogicBase
{
    public override string From => "hdr";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Radiance HDR to APNG";
}
