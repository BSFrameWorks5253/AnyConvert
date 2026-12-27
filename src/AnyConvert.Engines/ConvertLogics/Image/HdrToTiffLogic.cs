using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Radiance HDR → TIFF.</summary>
public sealed class HdrToTiffLogic : ConversionPairLogicBase
{
    public override string From => "hdr";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Radiance HDR to TIFF";
}
