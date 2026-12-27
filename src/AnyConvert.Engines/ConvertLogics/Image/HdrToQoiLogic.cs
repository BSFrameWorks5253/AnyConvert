using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Radiance HDR → QOI.</summary>
public sealed class HdrToQoiLogic : ConversionPairLogicBase
{
    public override string From => "hdr";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Radiance HDR to QOI";
}
