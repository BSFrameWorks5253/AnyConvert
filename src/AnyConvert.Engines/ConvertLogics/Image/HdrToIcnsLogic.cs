using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Radiance HDR → ICNS.</summary>
public sealed class HdrToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "hdr";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Radiance HDR to ICNS";
}
