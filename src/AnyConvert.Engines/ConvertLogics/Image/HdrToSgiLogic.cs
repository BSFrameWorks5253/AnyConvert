using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Radiance HDR → SGI.</summary>
public sealed class HdrToSgiLogic : ConversionPairLogicBase
{
    public override string From => "hdr";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Radiance HDR to SGI";
}
