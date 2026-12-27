using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Radiance HDR → DPX.</summary>
public sealed class HdrToDpxLogic : ConversionPairLogicBase
{
    public override string From => "hdr";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Radiance HDR to DPX";
}
