using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Radiance HDR → PCX.</summary>
public sealed class HdrToPcxLogic : ConversionPairLogicBase
{
    public override string From => "hdr";
    public override string To => "pcx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Radiance HDR to PCX";
}
