using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Radiance HDR → ICO.</summary>
public sealed class HdrToIcoLogic : ConversionPairLogicBase
{
    public override string From => "hdr";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Radiance HDR to ICO";
}
