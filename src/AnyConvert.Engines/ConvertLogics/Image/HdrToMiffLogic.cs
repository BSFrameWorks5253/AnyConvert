using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Radiance HDR → MIFF.</summary>
public sealed class HdrToMiffLogic : ConversionPairLogicBase
{
    public override string From => "hdr";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Radiance HDR to MIFF";
}
