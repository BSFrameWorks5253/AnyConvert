using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Radiance HDR → PFM.</summary>
public sealed class HdrToPfmLogic : ConversionPairLogicBase
{
    public override string From => "hdr";
    public override string To => "pfm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Radiance HDR to PFM";
}
