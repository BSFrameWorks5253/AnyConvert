using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Radiance HDR → XBM.</summary>
public sealed class HdrToXbmLogic : ConversionPairLogicBase
{
    public override string From => "hdr";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Radiance HDR to XBM";
}
